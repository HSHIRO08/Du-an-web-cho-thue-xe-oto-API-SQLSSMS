using System;
using System.Linq;
using System.Web.Mvc;
using Webchothuexeoto.Data;
using Webchothuexeoto.Models;
using Webchothuexeoto.ViewModels;
using System.Data.Entity;

namespace Webchothuexeoto.Controllers
{
    [Authorize]
    public class DatXeController : Controller
    {
        private readonly ChothuexeotoDbContext _context;

        public DatXeController()
        {
            _context = new ChothuexeotoDbContext();
        }

        // GET: DatXe/Tao/5
        public ActionResult Tao(int xeId)
        {
            var xe = _context.Xe.Find(xeId);
            if (xe == null)
            {
                return HttpNotFound();
            }

            var viewModel = new DatXeViewModel
            {
                XeId = xe.Id,
                TenXe = xe.TenXe,
                BienSoXe = xe.BienSoXe,
                HinhAnhXe = xe.HinhAnh,
                GiaTheoNgay = xe.GiaThueTheoNgay,
                NgayBatDau = DateTime.Now.AddDays(1),
                NgayKetThuc = DateTime.Now.AddDays(2)
            };

            return View(viewModel);
        }

        // POST: DatXe/Tao
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Tao(DatXeViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Ki?m tra ngày
                if (model.NgayKetThuc <= model.NgayBatDau)
                {
                    ModelState.AddModelError("NgayKetThuc", "Ngày k?t thúc ph?i sau ngày b?t ??u");
                    return View(model);
                }

                // Ki?m tra xe có s?n không
                var xe = _context.Xe.Find(model.XeId);
                if (xe == null || xe.TrangThai != "Available")
                {
                    ModelState.AddModelError("", "Xe không kh? d?ng");
                    return View(model);
                }

                // Ki?m tra xung ??t th?i gian
                var hasConflict = _context.DatXe.Any(d => 
                    d.XeId == model.XeId && 
                    (d.TrangThai == "Confirmed" || d.TrangThai == "InProgress") &&
                    ((d.NgayBatDau >= model.NgayBatDau && d.NgayBatDau < model.NgayKetThuc) ||
                     (d.NgayKetThuc > model.NgayBatDau && d.NgayKetThuc <= model.NgayKetThuc) ||
                     (d.NgayBatDau <= model.NgayBatDau && d.NgayKetThuc >= model.NgayKetThuc)));

                if (hasConflict)
                {
                    ModelState.AddModelError("", "Xe ?ã ???c ??t trong kho?ng th?i gian này");
                    return View(model);
                }

                var userId = GetCurrentUserId();
                var khachHang = _context.KhachHang.FirstOrDefault(k => k.NguoiDungId == userId);
                if (khachHang == null)
                {
                    TempData["ErrorMessage"] = "Vui lòng hoàn thi?n thông tin khách hàng tr??c khi ??t xe";
                    return RedirectToAction("CapNhat", "KhachHang");
                }

                var soNgayThue = (model.NgayKetThuc - model.NgayBatDau).Days;
                var tongTien = soNgayThue * model.GiaTheoNgay;

                var datXe = new DatXe
                {
                    KhachHangId = khachHang.Id,
                    XeId = model.XeId,
                    NgayBatDau = model.NgayBatDau,
                    NgayKetThuc = model.NgayKetThuc,
                    SoNgayThue = soNgayThue,
                    GiaTheoNgay = model.GiaTheoNgay,
                    TongTien = tongTien,
                    DiaDiemNhan = model.DiaDiemNhan,
                    DiaDiemTra = model.DiaDiemTra,
                    GhiChu = model.GhiChu,
                    TrangThai = "Pending",
                    NgayDat = DateTime.Now
                };

                _context.DatXe.Add(datXe);
                _context.SaveChanges();

                return RedirectToAction("XacNhan", new { id = datXe.Id });
            }

            return View(model);
        }

        // GET: DatXe/XacNhan/5
        public ActionResult XacNhan(int id)
        {
            var datXe = _context.DatXe.Include(d => d.Xe).FirstOrDefault(d => d.Id == id);
            if (datXe == null)
            {
                return HttpNotFound();
            }

            var viewModel = new XacNhanDatXeViewModel
            {
                ThongTinDatXe = new DatXeViewModel
                {
                    Id = datXe.Id,
                    XeId = datXe.XeId,
                    TenXe = datXe.Xe?.TenXe,
                    BienSoXe = datXe.Xe?.BienSoXe,
                    HinhAnhXe = datXe.Xe?.HinhAnh,
                    NgayBatDau = datXe.NgayBatDau,
                    NgayKetThuc = datXe.NgayKetThuc,
                    SoNgayThue = datXe.SoNgayThue,
                    GiaTheoNgay = datXe.GiaTheoNgay,
                    TongTien = datXe.TongTien,
                    DiaDiemNhan = datXe.DiaDiemNhan,
                    DiaDiemTra = datXe.DiaDiemTra,
                    TrangThai = datXe.TrangThai
                }
            };

            return View(viewModel);
        }

        // POST: DatXe/XacNhan
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XacNhan(XacNhanDatXeViewModel model)
        {
            if (ModelState.IsValid && model.DongYDieuKhoan)
            {
                var datXe = _context.DatXe.Find(model.ThongTinDatXe.Id);
                if (datXe == null)
                {
                    return HttpNotFound();
                }

                // T?o b?n ghi thanh toán
                var thanhToan = new ThanhToan
                {
                    DatXeId = datXe.Id,
                    MaGiaoDich = GenerateMaGiaoDich(),
                    SoTien = datXe.TongTien,
                    PhuongThucThanhToan = model.PhuongThucThanhToan,
                    TrangThai = "Pending",
                    NgayThanhToan = DateTime.Now
                };

                _context.ThanhToan.Add(thanhToan);

                // C?p nh?t tr?ng thái ??n ??t
                datXe.TrangThai = "Confirmed";
                datXe.NgayXacNhan = DateTime.Now;

                _context.SaveChanges();

                TempData["SuccessMessage"] = "??t xe thành công!";
                return RedirectToAction("ThanhCong", new { id = datXe.Id });
            }

            if (!model.DongYDieuKhoan)
            {
                ModelState.AddModelError("DongYDieuKhoan", "Vui lòng ??ng ý v?i ?i?u kho?n");
            }

            // Reload data for view
            var reloadDatXe = _context.DatXe.Include(d => d.Xe).FirstOrDefault(d => d.Id == model.ThongTinDatXe.Id);
            if (reloadDatXe != null)
            {
                model.ThongTinDatXe = new DatXeViewModel
                {
                    Id = reloadDatXe.Id,
                    XeId = reloadDatXe.XeId,
                    TenXe = reloadDatXe.Xe?.TenXe,
                    HinhAnhXe = reloadDatXe.Xe?.HinhAnh,
                    NgayBatDau = reloadDatXe.NgayBatDau,
                    NgayKetThuc = reloadDatXe.NgayKetThuc,
                    SoNgayThue = reloadDatXe.SoNgayThue,
                    GiaTheoNgay = reloadDatXe.GiaTheoNgay,
                    TongTien = reloadDatXe.TongTien,
                    DiaDiemNhan = reloadDatXe.DiaDiemNhan,
                    TrangThai = reloadDatXe.TrangThai
                };
            }

            return View(model);
        }

        // GET: DatXe/ThanhCong/5
        public ActionResult ThanhCong(int id)
        {
            var datXe = _context.DatXe.Include(d => d.Xe).FirstOrDefault(d => d.Id == id);
            if (datXe == null)
            {
                return HttpNotFound();
            }

            var viewModel = new DatXeViewModel
            {
                Id = datXe.Id,
                XeId = datXe.XeId,
                TenXe = datXe.Xe?.TenXe,
                HinhAnhXe = datXe.Xe?.HinhAnh,
                NgayBatDau = datXe.NgayBatDau,
                NgayKetThuc = datXe.NgayKetThuc,
                SoNgayThue = datXe.SoNgayThue,
                TongTien = datXe.TongTien,
                TrangThai = datXe.TrangThai,
                NgayDat = datXe.NgayDat
            };

            return View(viewModel);
        }

        // GET: DatXe/DanhSach
        public ActionResult DanhSach()
        {
            var userId = GetCurrentUserId();
            var khachHang = _context.KhachHang.FirstOrDefault(k => k.NguoiDungId == userId);
            if (khachHang == null)
            {
                return View(new System.Collections.Generic.List<DatXeViewModel>());
            }

            var danhSachDatXe = _context.DatXe
                .Include(d => d.Xe)
                .Where(d => d.KhachHangId == khachHang.Id)
                .OrderByDescending(d => d.NgayDat)
                .ToList()
                .Select(d => new DatXeViewModel
                {
                    Id = d.Id,
                    XeId = d.XeId,
                    TenXe = d.Xe?.TenXe,
                    BienSoXe = d.Xe?.BienSoXe,
                    HinhAnhXe = d.Xe?.HinhAnh,
                    NgayBatDau = d.NgayBatDau,
                    NgayKetThuc = d.NgayKetThuc,
                    SoNgayThue = d.SoNgayThue,
                    GiaTheoNgay = d.GiaTheoNgay,
                    TongTien = d.TongTien,
                    DiaDiemNhan = d.DiaDiemNhan,
                    TrangThai = d.TrangThai,
                    NgayDat = d.NgayDat
                })
                .ToList();

            return View(danhSachDatXe);
        }

        // GET: DatXe/ChiTiet/5
        public ActionResult ChiTiet(int id)
        {
            var datXe = _context.DatXe.Include(d => d.Xe).FirstOrDefault(d => d.Id == id);
            if (datXe == null)
            {
                return HttpNotFound();
            }

            var viewModel = new DatXeViewModel
            {
                Id = datXe.Id,
                XeId = datXe.XeId,
                TenXe = datXe.Xe?.TenXe,
                BienSoXe = datXe.Xe?.BienSoXe,
                HinhAnhXe = datXe.Xe?.HinhAnh,
                NgayBatDau = datXe.NgayBatDau,
                NgayKetThuc = datXe.NgayKetThuc,
                SoNgayThue = datXe.SoNgayThue,
                GiaTheoNgay = datXe.GiaTheoNgay,
                TongTien = datXe.TongTien,
                DiaDiemNhan = datXe.DiaDiemNhan,
                DiaDiemTra = datXe.DiaDiemTra,
                GhiChu = datXe.GhiChu,
                TrangThai = datXe.TrangThai,
                NgayDat = datXe.NgayDat
            };

            return View(viewModel);
        }

        // POST: DatXe/Huy/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Huy(int id)
        {
            var datXe = _context.DatXe.Find(id);
            if (datXe == null)
            {
                return HttpNotFound();
            }

            if (datXe.TrangThai == "Pending" || datXe.TrangThai == "Confirmed")
            {
                datXe.TrangThai = "Cancelled";
                _context.SaveChanges();
                TempData["SuccessMessage"] = "?ã h?y ??n ??t xe thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không th? h?y ??n này!";
            }

            return RedirectToAction("DanhSach");
        }

        // GET: DatXe/QuanLy (Admin/NhaCungCap)
        [Authorize(Roles = "Admin,NhaCungCap")]
        public ActionResult QuanLy()
        {
            var danhSach = _context.DatXe
                .Include(d => d.Xe)
                .Include(d => d.KhachHang)
                .Include(d => d.KhachHang.NguoiDung)
                .OrderByDescending(d => d.NgayDat)
                .ToList()
                .Select(d => new QuanLyDatXeViewModel
                {
                    Id = d.Id,
                    MaDatXe = "DX" + d.Id.ToString("D6"),
                    TenKhachHang = d.KhachHang?.NguoiDung?.HoTen,
                    SoDienThoai = d.KhachHang?.NguoiDung?.SoDienThoai,
                    TenXe = d.Xe?.TenXe,
                    BienSoXe = d.Xe?.BienSoXe,
                    NgayBatDau = d.NgayBatDau,
                    NgayKetThuc = d.NgayKetThuc,
                    SoNgayThue = d.SoNgayThue,
                    TongTien = d.TongTien,
                    TrangThai = d.TrangThai,
                    NgayDat = d.NgayDat
                })
                .ToList();

            return View(danhSach);
        }

        private string GenerateMaGiaoDich()
        {
            return "GD" + DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next(100, 999);
        }

        private int GetCurrentUserId()
        {
            if (Session["UserId"] != null)
            {
                return (int)Session["UserId"];
            }

            var email = User.Identity.Name;
            if (string.IsNullOrEmpty(email))
            {
                return 0;
            }

            var user = _context.NguoiDung.FirstOrDefault(u => u.Email == email);
            if (user != null)
            {
                Session["UserId"] = user.Id;
                return user.Id;
            }

            return 0;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
