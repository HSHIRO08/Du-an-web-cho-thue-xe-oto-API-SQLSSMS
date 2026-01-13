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
    public class KhachHangController : Controller
    {
        private readonly ChothuexeotoDbContext _context;

        public KhachHangController()
        {
            _context = new ChothuexeotoDbContext();
        }

        // GET: KhachHang/ThongTin
        public ActionResult ThongTin()
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            var nguoiDung = _context.NguoiDung.Find(userId);
            if (nguoiDung == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var khachHang = _context.KhachHang
                .FirstOrDefault(k => k.NguoiDungId == userId);

            if (khachHang == null)
            {
                // T?o b?n ghi khách hàng m?i n?u ch?a có
                khachHang = new KhachHang
                {
                    NguoiDungId = userId,
                    DaXacThuc = false,
                    NgayDangKy = DateTime.Now
                };
                _context.KhachHang.Add(khachHang);
                _context.SaveChanges();
            }

            var viewModel = new KhachHangViewModel
            {
                Id = khachHang.Id,
                NguoiDungId = nguoiDung.Id,
                HoTen = nguoiDung.HoTen,
                Email = nguoiDung.Email,
                SoDienThoai = nguoiDung.SoDienThoai,
                CMND = khachHang.CMND,
                BangLai = khachHang.BangLai,
                NgaySinh = khachHang.NgaySinh,
                GioiTinh = khachHang.GioiTinh,
                DiaChiChiTiet = khachHang.DiaChiChiTiet,
                DaXacThuc = khachHang.DaXacThuc,
                NgayDangKy = khachHang.NgayDangKy
            };

            return View(viewModel);
        }

        // GET: KhachHang/CapNhat
        public ActionResult CapNhat()
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            var nguoiDung = _context.NguoiDung.Find(userId);
            if (nguoiDung == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var khachHang = _context.KhachHang
                .FirstOrDefault(k => k.NguoiDungId == nguoiDung.Id);

            var viewModel = new CapNhatThongTinKhachHangViewModel
            {
                HoTen = nguoiDung.HoTen,
                SoDienThoai = nguoiDung.SoDienThoai,
                CMND = khachHang?.CMND,
                BangLai = khachHang?.BangLai,
                NgaySinh = khachHang?.NgaySinh,
                GioiTinh = khachHang?.GioiTinh,
                DiaChiChiTiet = khachHang?.DiaChiChiTiet
            };

            return View(viewModel);
        }

        // POST: KhachHang/CapNhat
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CapNhat(CapNhatThongTinKhachHangViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = GetCurrentUserId();
                var nguoiDung = _context.NguoiDung.Find(userId);
                if (nguoiDung == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                // C?p nh?t thông tin ng??i dùng
                nguoiDung.HoTen = model.HoTen;
                nguoiDung.SoDienThoai = model.SoDienThoai;

                // Ki?m tra b?n ghi khách hàng
                var khachHang = _context.KhachHang
                    .FirstOrDefault(k => k.NguoiDungId == nguoiDung.Id);

                if (khachHang == null)
                {
                    // T?o m?i b?n ghi khách hàng
                    khachHang = new KhachHang
                    {
                        NguoiDungId = nguoiDung.Id,
                        CMND = model.CMND,
                        BangLai = model.BangLai,
                        NgaySinh = model.NgaySinh,
                        GioiTinh = model.GioiTinh,
                        DiaChiChiTiet = model.DiaChiChiTiet,
                        DaXacThuc = false,
                        NgayDangKy = DateTime.Now
                    };
                    _context.KhachHang.Add(khachHang);
                }
                else
                {
                    // C?p nh?t b?n ghi khách hàng
                    khachHang.CMND = model.CMND;
                    khachHang.BangLai = model.BangLai;
                    khachHang.NgaySinh = model.NgaySinh;
                    khachHang.GioiTinh = model.GioiTinh;
                    khachHang.DiaChiChiTiet = model.DiaChiChiTiet;
                }

                _context.SaveChanges();

                TempData["SuccessMessage"] = "C?p nh?t thông tin thành công!";
                return RedirectToAction("ThongTin");
            }

            return View(model);
        }

        // GET: KhachHang/LichSuThue
        public ActionResult LichSuThue()
        {
            var userId = GetCurrentUserId();
            var khachHang = _context.KhachHang
                .FirstOrDefault(k => k.NguoiDungId == userId);

            if (khachHang == null)
            {
                return View(new System.Collections.Generic.List<DatXeViewModel>());
            }

            var lichSu = _context.DatXe
                .Include(d => d.Xe)
                .Where(d => d.KhachHangId == khachHang.Id && d.TrangThai == "Completed")
                .OrderByDescending(d => d.NgayHoanThanh)
                .ToList()
                .Select(d => new DatXeViewModel
                {
                    Id = d.Id,
                    XeId = d.XeId,
                    TenXe = d.Xe?.TenXe,
                    HinhAnhXe = d.Xe?.HinhAnh,
                    NgayBatDau = d.NgayBatDau,
                    NgayKetThuc = d.NgayKetThuc,
                    SoNgayThue = d.SoNgayThue,
                    TongTien = d.TongTien,
                    TrangThai = d.TrangThai,
                    NgayDat = d.NgayDat
                })
                .ToList();

            return View(lichSu);
        }

        // GET: KhachHang/QuanLy (Admin only)
        [Authorize(Roles = "Admin")]
        public ActionResult QuanLy()
        {
            var danhSachKhachHang = _context.KhachHang
                .Include(k => k.NguoiDung)
                .ToList()
                .Select(k => new KhachHangViewModel
                {
                    Id = k.Id,
                    NguoiDungId = k.NguoiDungId,
                    HoTen = k.NguoiDung?.HoTen,
                    Email = k.NguoiDung?.Email,
                    SoDienThoai = k.NguoiDung?.SoDienThoai,
                    CMND = k.CMND,
                    BangLai = k.BangLai,
                    DaXacThuc = k.DaXacThuc,
                    NgayDangKy = k.NgayDangKy
                })
                .OrderByDescending(k => k.NgayDangKy)
                .ToList();

            return View(danhSachKhachHang);
        }

        // POST: KhachHang/XacThuc/5 (Admin only)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult XacThuc(int id)
        {
            var khachHang = _context.KhachHang.Find(id);
            if (khachHang == null)
            {
                return HttpNotFound();
            }

            khachHang.DaXacThuc = !khachHang.DaXacThuc;
            _context.SaveChanges();

            TempData["SuccessMessage"] = khachHang.DaXacThuc ? "?ã xác th?c khách hàng!" : "?ã h?y xác th?c khách hàng!";
            return RedirectToAction("QuanLy");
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
