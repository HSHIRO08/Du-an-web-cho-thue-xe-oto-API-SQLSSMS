using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Webchothuexeoto.Data;
using Webchothuexeoto.Models;
using Webchothuexeoto.ViewModels;

namespace Webchothuexeoto.Controllers
{
    public class AccountController : Controller
    {
        private readonly ChothuexeotoDbContext _context;

        public AccountController()
        {
            _context = new ChothuexeotoDbContext();
        }

        // GET: Account/Login
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(DangNhapViewModel model, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                var user = _context.NguoiDung.FirstOrDefault(u => 
                    u.Email == model.Email && 
                    u.MatKhau == model.MatKhau && 
                    u.TrangThai == true);

                if (user != null)
                {
                    // Create authentication ticket
                    FormsAuthentication.SetAuthCookie(user.Email, model.GhiNho);

                    // Store user info in session
                    Session["UserId"] = user.Id;
                    Session["UserName"] = user.HoTen;
                    Session["UserEmail"] = user.Email;
                    Session["UserRole"] = user.VaiTro;

                    // Redirect based on role
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }

                    switch (user.VaiTro)
                    {
                        case "Admin":
                            return RedirectToAction("Admin", "Dashboard");
                        case "NhaCungCap":
                            return RedirectToAction("NhaCungCap", "Dashboard");
                        case "KhachHang":
                            return RedirectToAction("KhachHang", "Dashboard");
                        default:
                            return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Email ho?c m?t kh?u không ?úng");
                }
            }

            return View(model);
        }

        // GET: Account/Register
        [AllowAnonymous]
        public ActionResult Register()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Register(DangKyViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if email already exists
                if (_context.NguoiDung.Any(u => u.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "Email này ?ã ???c s? d?ng");
                    return View(model);
                }

                // Ch? cho phép ??ng ký tài kho?n khách hàng
                var nguoiDung = new NguoiDung
                {
                    HoTen = model.HoTen,
                    Email = model.Email,
                    MatKhau = model.MatKhau,
                    SoDienThoai = model.SoDienThoai,
                    DiaChi = model.DiaChi,
                    VaiTro = "KhachHang", // Ch? cho phép ??ng ký khách hàng
                    NgayTao = DateTime.Now,
                    TrangThai = true
                };

                _context.NguoiDung.Add(nguoiDung);
                _context.SaveChanges();

                // T?o b?n ghi khách hàng
                var khachHang = new KhachHang
                {
                    NguoiDungId = nguoiDung.Id,
                    DaXacThuc = false,
                    NgayDangKy = DateTime.Now
                };
                _context.KhachHang.Add(khachHang);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "??ng ký thành công! Vui lòng ??ng nh?p.";
                return RedirectToAction("Login");
            }

            return View(model);
        }

        // GET: Account/ForgotPassword
        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        // POST: Account/ForgotPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(QuenMatKhauViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _context.NguoiDung.FirstOrDefault(u => u.Email == model.Email);
                if (user != null)
                {
                    TempData["SuccessMessage"] = "H??ng d?n ??t l?i m?t kh?u ?ã ???c g?i ??n email c?a b?n.";
                    return RedirectToAction("Login");
                }
                else
                {
                    ModelState.AddModelError("Email", "Email không t?n t?i trong h? th?ng");
                }
            }

            return View(model);
        }

        // GET: Account/ChangePassword
        [Authorize]
        public ActionResult ChangePassword()
        {
            return View();
        }

        // POST: Account/ChangePassword
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(DoiMatKhauViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = GetCurrentUserId();
                var user = _context.NguoiDung.Find(userId);

                if (user != null && user.MatKhau == model.MatKhauHienTai)
                {
                    user.MatKhau = model.MatKhauMoi;
                    _context.SaveChanges();

                    TempData["SuccessMessage"] = "??i m?t kh?u thành công!";
                    return RedirectToAction("ThongTin", "KhachHang");
                }
                else
                {
                    ModelState.AddModelError("MatKhauHienTai", "M?t kh?u hi?n t?i không ?úng");
                }
            }

            return View(model);
        }

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();

            if (Request.Cookies[FormsAuthentication.FormsCookieName] != null)
            {
                var cookie = new HttpCookie(FormsAuthentication.FormsCookieName)
                {
                    Expires = DateTime.Now.AddDays(-1)
                };
                Response.Cookies.Add(cookie);
            }

            return RedirectToAction("Index", "Home");
        }

        // GET: Account/AccessDenied
        [AllowAnonymous]
        public ActionResult AccessDenied()
        {
            return View();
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