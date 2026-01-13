using System;
using System.Linq;
using System.Web.Mvc;
using Webchothuexeoto.Data;
using Webchothuexeoto.ViewModels;
using System.Data.Entity;

namespace Webchothuexeoto.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ChothuexeotoDbContext _context;

        public DashboardController()
        {
            _context = new ChothuexeotoDbContext();
        }

        // GET: Dashboard
        public ActionResult Index()
        {
            var currentUserId = GetCurrentUserId();
            var user = _context.NguoiDung.Find(currentUserId);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            switch (user.VaiTro)
            {
                case "KhachHang":
                    return RedirectToAction("KhachHang");
                case "Admin":
                    return RedirectToAction("Admin");
                default:
                    return RedirectToAction("Index", "Home");
            }
        }

        // GET: Dashboard/KhachHang
        [Authorize]
        public ActionResult KhachHang()
        {
            var userId = GetCurrentUserId();
            var khachHang = _context.KhachHang.FirstOrDefault(k => k.NguoiDungId == userId);
            if (khachHang == null)
            {
                // T?o b?n ghi khách hàng n?u ch?a có
                var nguoiDung = _context.NguoiDung.Find(userId);
                if (nguoiDung != null && nguoiDung.VaiTro == "KhachHang")
                {
                    khachHang = new Models.KhachHang
                    {
                        NguoiDungId = userId,
                        DaXacThuc = false,
                        NgayDangKy = DateTime.Now
                    };
                    _context.KhachHang.Add(khachHang);
                    _context.SaveChanges();
                }
                else
                {
                    return RedirectToAction("CapNhat", "KhachHang");
                }
            }

            var danhSachDatXe = _context.DatXe.Include(d => d.Xe).Where(d => d.KhachHangId == khachHang.Id);

            var viewModel = new DashboardKhachHangViewModel
            {
                TongDonDat = danhSachDatXe.Count(),
                DonDangThue = danhSachDatXe.Count(d => d.TrangThai == "InProgress"),
                DonHoanThanh = danhSachDatXe.Count(d => d.TrangThai == "Completed"),
                DonDaHuy = danhSachDatXe.Count(d => d.TrangThai == "Cancelled"),
                TongChiTieu = danhSachDatXe
                    .Where(d => d.TrangThai == "Completed")
                    .Sum(d => (decimal?)d.TongTien) ?? 0,
                DonDatGanDay = danhSachDatXe
                    .OrderByDescending(d => d.NgayDat)
                    .Take(5)
                    .ToList()
                    .Select(d => new DatXeViewModel
                    {
                        Id = d.Id,
                        TenXe = d.Xe?.TenXe,
                        HinhAnhXe = d.Xe?.HinhAnh,
                        NgayBatDau = d.NgayBatDau,
                        NgayKetThuc = d.NgayKetThuc,
                        TongTien = d.TongTien,
                        TrangThai = d.TrangThai,
                        NgayDat = d.NgayDat
                    })
                    .ToList(),
                XeGoiY = _context.Xe
                    .Where(x => x.TrangThai == "Available")
                    .OrderBy(x => Guid.NewGuid())
                    .Take(4)
                    .ToList()
                    .Select(x => new XeViewModel
                    {
                        Id = x.Id,
                        TenXe = x.TenXe,
                        HangXe = x.HangXe,
                        GiaThueTheoNgay = x.GiaThueTheoNgay,
                        HinhAnh = x.HinhAnh
                    })
                    .ToList()
            };

            return View(viewModel);
        }

        // GET: Dashboard/Admin
        [Authorize(Roles = "Admin")]
        public ActionResult Admin()
        {
            var namHienTai = DateTime.Now.Year;
            var thangHienTai = DateTime.Now.Month;

            var tongDonDat = _context.DatXe.Count();
            var donDatHoanThanh = _context.DatXe.Count(d => d.TrangThai == "Completed");

            var viewModel = new DashboardAdminViewModel
            {
                TongNguoiDung = _context.NguoiDung.Count(),
                TongKhachHang = _context.KhachHang.Count(),
                TongNhaCungCap = 0, // Không có nhà cung c?p riêng
                TongXe = _context.Xe.Count(),
                TongDonDat = tongDonDat,
                DonDatMoi = _context.DatXe.Count(d => d.TrangThai == "Pending"),
                DoanhThuThang = _context.DatXe
                    .Where(d => d.TrangThai == "Completed" && 
                           d.NgayHoanThanh.HasValue &&
                           d.NgayHoanThanh.Value.Month == thangHienTai &&
                           d.NgayHoanThanh.Value.Year == namHienTai)
                    .Sum(d => (decimal?)d.TongTien) ?? 0,
                DoanhThuNam = _context.DatXe
                    .Where(d => d.TrangThai == "Completed" && 
                           d.NgayHoanThanh.HasValue &&
                           d.NgayHoanThanh.Value.Year == namHienTai)
                    .Sum(d => (decimal?)d.TongTien) ?? 0,
                TyLeHoanThanh = tongDonDat > 0 ? (decimal)donDatHoanThanh / tongDonDat * 100 : 0,
                BieuDoDoanhThu = new System.Collections.Generic.List<ThongKeDoanhThuTheoThang>(),
                XePhoBien = new System.Collections.Generic.List<ThongKeXePhoBien>(),
                NhaCungCapTopDoanhThu = new System.Collections.Generic.List<ThongKeNhaCungCap>(),
                YeuCauHoTroMoi = new System.Collections.Generic.List<HoTroKhachHangViewModel>()
            };

            return View(viewModel);
        }

        private int GetCurrentUserId()
        {
            if (Session["UserId"] != null)
            {
                return (int)Session["UserId"];
            }

            var email = User.Identity.Name;
            if (!string.IsNullOrEmpty(email))
            {
                var user = _context.NguoiDung.FirstOrDefault(u => u.Email == email);
                if (user != null)
                {
                    Session["UserId"] = user.Id;
                    return user.Id;
                }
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
