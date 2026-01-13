using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Webchothuexeoto.Data;
using Webchothuexeoto.ViewModels;

namespace Webchothuexeoto.Controllers
{
    public class HomeController : Controller
    {
        private readonly ChothuexeotoDbContext _context;

        public HomeController()
        {
            _context = new ChothuexeotoDbContext();
        }

        public ActionResult Index()
        {
            ViewBag.Title = "Trang chủ - Cho Thuê Xe Ô Tô";

            // Lấy danh sách xe nổi bật
            var xeNoiBat = _context.Xe
                .Where(x => x.TrangThai == "Available")
                .OrderByDescending(x => x.NgayTao)
                .Take(6)
                .ToList()
                .Select(x => new XeViewModel
                {
                    Id = x.Id,
                    TenXe = x.TenXe,
                    HangXe = x.HangXe,
                    LoaiXe = x.LoaiXe,
                    SoChoNgoi = x.SoChoNgoi,
                    GiaThueTheoNgay = x.GiaThueTheoNgay,
                    HinhAnh = x.HinhAnh,
                    TrangThai = x.TrangThai
                })
                .ToList();

            ViewBag.XeNoiBat = xeNoiBat;

            // Thống kê
            ViewBag.TongXe = _context.Xe.Count(x => x.TrangThai == "Available");
            ViewBag.TongKhachHang = _context.KhachHang.Count();

            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Về chúng tôi";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Liên hệ";
            return View();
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
