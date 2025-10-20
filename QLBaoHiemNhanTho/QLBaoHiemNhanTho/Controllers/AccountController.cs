using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using MongoDB.Driver;
using QLBaoHiemNhanTho.Models;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.Helpers; // for Crypto

namespace QLBaoHiemNhanTho.Controllers
{
    public class AccountController : Controller
    {
        private readonly MongoDbContext _db = new MongoDbContext();

        // GET: /Account/Register
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // check email or username exists
            var exists = _db.Users.Find(u => u.Email == model.Email || u.UserName == model.UserName).FirstOrDefault();
            if (exists != null)
            {
                ModelState.AddModelError("", "Tên đăng nhập hoặc email đã tồn tại.");
                return View(model);
            }

            var passwordHash = Crypto.HashPassword(model.Password);

            var user = new AppUser
            {
                Id = model.Email, // bạn có thể dùng Guid.NewGuid().ToString()
                UserName = model.UserName,
                Email = model.Email,
                Phone = model.Phone,
                FullName = model.FullName,
                PasswordHash = passwordHash,
                Role = "User"
            };

            _db.Users.InsertOne(user);

            // đăng nhập tự động sau khi đăng ký
            FormsAuthentication.SetAuthCookie(user.Email, false);

            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Login
        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _db.Users.Find(u => u.Email == model.Email || u.UserName == model.Email).FirstOrDefault();
            if (user == null)
            {
                ModelState.AddModelError("", "Tài khoản không tồn tại.");
                return View(model);
            }

            // verify password
            bool ok = false;
            try
            {
                ok = Crypto.VerifyHashedPassword(user.PasswordHash, model.Password);
            }
            catch
            {
                ok = false;
            }

            if (!ok)
            {
                ModelState.AddModelError("", "Mật khẩu không chính xác.");
                return View(model);
            }

            FormsAuthentication.SetAuthCookie(user.Email, model.RememberMe);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Logout
        [Authorize]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }
    }

    // ViewModels
    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "Tên đăng nhập")]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Họ và tên")]
        public string FullName { get; set; }

        [Phone]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu ít nhất 6 ký tự")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Xác nhận mật khẩu")]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        public string ConfirmPassword { get; set; }
    }

    public class LoginViewModel
    {
        [Required]
        [Display(Name = "Email hoặc tên đăng nhập")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; }

        [Display(Name = "Ghi nhớ đăng nhập")]
        public bool RememberMe { get; set; }
    }
}
