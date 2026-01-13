using System;
using System.Linq;
using System.Web.Mvc;
using Webchothuexeoto.Data;
using Webchothuexeoto.Models;
using Webchothuexeoto.ViewModels;
using System.Data.Entity;

namespace Webchothuexeoto.Controllers
{
    public class XeController : Controller
    {
        private readonly ChothuexeotoDbContext _context;

        public XeController()
        {
            _context = new ChothuexeotoDbContext();
        }

        // GET: Xe
        public ActionResult Index()
        {
            try
            {
                var danhSachXe = _context.Xe
                    .Where(x => x.TrangThai == "Available")
                    .OrderByDescending(x => x.NgayTao)
                    .ToList()
                    .Select(x => new XeViewModel
                    {
                        Id = x.Id,
                        TenXe = x.TenXe,
                        BienSoXe = x.BienSoXe,
                        HangXe = x.HangXe,
                        MauXe = x.MauXe,
                        NamSanXuat = x.NamSanXuat,
                        SoChoNgoi = x.SoChoNgoi,
                        LoaiXe = x.LoaiXe,
                        GiaThueTheoNgay = x.GiaThueTheoNgay,
                        MoTa = x.MoTa,
                        HinhAnh = x.HinhAnh,
                        TrangThai = x.TrangThai
                    })
                    .ToList();

                return View(danhSachXe);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Lỗi: " + ex.Message;
                return View(new System.Collections.Generic.List<XeViewModel>());
            }
        }

        // GET: Xe/TimKiem
        public ActionResult TimKiem(TimKiemXeViewModel model)
        {
            if (model == null)
            {
                model = new TimKiemXeViewModel();
            }

            var query = _context.Xe.Where(x => x.TrangThai == "Available");

            if (!string.IsNullOrEmpty(model.LoaiXe))
            {
                query = query.Where(x => x.LoaiXe == model.LoaiXe);
            }

            if (!string.IsNullOrEmpty(model.HangXe))
            {
                query = query.Where(x => x.HangXe.Contains(model.HangXe));
            }

            if (model.SoChoNgoi.HasValue)
            {
                query = query.Where(x => x.SoChoNgoi >= model.SoChoNgoi.Value);
            }

            if (model.GiaTu.HasValue)
            {
                query = query.Where(x => x.GiaThueTheoNgay >= model.GiaTu.Value);
            }

            if (model.GiaDen.HasValue)
            {
                query = query.Where(x => x.GiaThueTheoNgay <= model.GiaDen.Value);
            }

            model.DanhSachXe = query.OrderByDescending(x => x.NgayTao).ToList().Select(x => new XeViewModel
            {
                Id = x.Id,
                TenXe = x.TenXe,
                BienSoXe = x.BienSoXe,
                HangXe = x.HangXe,
                MauXe = x.MauXe,
                NamSanXuat = x.NamSanXuat,
                SoChoNgoi = x.SoChoNgoi,
                LoaiXe = x.LoaiXe,
                GiaThueTheoNgay = x.GiaThueTheoNgay,
                MoTa = x.MoTa,
                HinhAnh = x.HinhAnh,
                TrangThai = x.TrangThai
            }).ToList();

            return View(model);
        }

        // GET: Xe/ChiTiet/5
        public ActionResult ChiTiet(int id)
        {
            var xe = _context.Xe.FirstOrDefault(x => x.Id == id);
            if (xe == null)
            {
                return HttpNotFound();
            }

            var danhGia = _context.LichSuThue
                .Include(l => l.KhachHang)
                .Include(l => l.KhachHang.NguoiDung)
                .Where(l => l.XeId == id && l.DanhGia.HasValue)
                .ToList()
                .Select(l => new DanhGiaXeViewModel
                {
                    TenKhachHang = l.KhachHang != null && l.KhachHang.NguoiDung != null ? l.KhachHang.NguoiDung.HoTen : "Khách hàng",
                    DiemDanhGia = l.DanhGia.Value,
                    NhanXet = l.NhanXet,
                    NgayDanhGia = l.NgayTraXe ?? DateTime.Now
                })
                .OrderByDescending(d => d.NgayDanhGia)
                .Take(10)
                .ToList();

            var viewModel = new ChiTietXeViewModel
            {
                Xe = new XeViewModel
                {
                    Id = xe.Id,
                    TenXe = xe.TenXe,
                    BienSoXe = xe.BienSoXe,
                    HangXe = xe.HangXe,
                    MauXe = xe.MauXe,
                    NamSanXuat = xe.NamSanXuat,
                    SoChoNgoi = xe.SoChoNgoi,
                    LoaiXe = xe.LoaiXe,
                    GiaThueTheoNgay = xe.GiaThueTheoNgay,
                    MoTa = xe.MoTa,
                    HinhAnh = xe.HinhAnh,
                    TrangThai = xe.TrangThai
                },
                DanhSachDanhGia = danhGia,
                DiemTrungBinh = danhGia.Any() ? danhGia.Average(d => d.DiemDanhGia) : 0,
                TongDanhGia = danhGia.Count
            };

            return View(viewModel);
        }

        // GET: Xe/Tao (Admin only - không có NhaCungCap)
        [Authorize(Roles = "Admin")]
        public ActionResult Tao()
        {
            return View(new XeViewModel());
        }

        // POST: Xe/Tao
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult Tao(XeViewModel model)
        {
            if (ModelState.IsValid)
            {
                var xe = new Xe
                {
                    NhaCungCapId = GetCurrentUserId(),
                    TenXe = model.TenXe,
                    BienSoXe = model.BienSoXe,
                    HangXe = model.HangXe,
                    MauXe = model.MauXe,
                    NamSanXuat = model.NamSanXuat,
                    SoChoNgoi = model.SoChoNgoi,
                    LoaiXe = model.LoaiXe,
                    GiaThueTheoNgay = model.GiaThueTheoNgay,
                    MoTa = model.MoTa,
                    HinhAnh = model.HinhAnh,
                    TrangThai = "Available",
                    NgayTao = DateTime.Now
                };

                _context.Xe.Add(xe);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Thêm xe thành công!";
                return RedirectToAction("Index");
            }

            return View(model);
        }

        // GET: Xe/Sua/5
        [Authorize(Roles = "Admin")]
        public ActionResult Sua(int id)
        {
            var xe = _context.Xe.Find(id);
            if (xe == null)
            {
                return HttpNotFound();
            }

            var viewModel = new XeViewModel
            {
                Id = xe.Id,
                TenXe = xe.TenXe,
                BienSoXe = xe.BienSoXe,
                HangXe = xe.HangXe,
                MauXe = xe.MauXe,
                NamSanXuat = xe.NamSanXuat,
                SoChoNgoi = xe.SoChoNgoi,
                LoaiXe = xe.LoaiXe,
                GiaThueTheoNgay = xe.GiaThueTheoNgay,
                MoTa = xe.MoTa,
                HinhAnh = xe.HinhAnh,
                TrangThai = xe.TrangThai
            };

            return View(viewModel);
        }

        // POST: Xe/Sua/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult Sua(XeViewModel model)
        {
            if (ModelState.IsValid)
            {
                var xe = _context.Xe.Find(model.Id);
                if (xe == null)
                {
                    return HttpNotFound();
                }

                xe.TenXe = model.TenXe;
                xe.BienSoXe = model.BienSoXe;
                xe.HangXe = model.HangXe;
                xe.MauXe = model.MauXe;
                xe.NamSanXuat = model.NamSanXuat;
                xe.SoChoNgoi = model.SoChoNgoi;
                xe.LoaiXe = model.LoaiXe;
                xe.GiaThueTheoNgay = model.GiaThueTheoNgay;
                xe.MoTa = model.MoTa;
                xe.HinhAnh = model.HinhAnh;
                xe.TrangThai = model.TrangThai;
                xe.NgayCapNhat = DateTime.Now;

                _context.SaveChanges();

                TempData["SuccessMessage"] = "Cập nhật xe thành công!";
                return RedirectToAction("Index");
            }

            return View(model);
        }

        // POST: Xe/Xoa/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult Xoa(int id)
        {
            var xe = _context.Xe.Find(id);
            if (xe == null)
            {
                return HttpNotFound();
            }

            var hasActiveBookings = _context.DatXe.Any(d => d.XeId == id && 
                (d.TrangThai == "Pending" || d.TrangThai == "Confirmed" || d.TrangThai == "InProgress"));

            if (hasActiveBookings)
            {
                TempData["ErrorMessage"] = "Không thể xóa xe đang có đơn hoạt động";
                return RedirectToAction("Index");
            }

            _context.Xe.Remove(xe);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Xóa xe thành công!";
            return RedirectToAction("Index");
        }

        private int GetCurrentUserId()
        {
            if (Session["UserId"] != null)
            {
                return (int)Session["UserId"];
            }
            return 1;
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
