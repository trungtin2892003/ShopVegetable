using System;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopVegetable.Data;
using ShopVegetable.Models;

namespace ShopVegetable.Controllers
{
    public class AccountController : Controller
    {
        private readonly VegetableDbContext _context;

        public AccountController(VegetableDbContext context)
        {
            _context = context;
        }

        // GET: Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(Login model)
        {
            if (ModelState.IsValid)
            {
                var user = _context.Users
                                   .Include(u => u.Role)
                                   .FirstOrDefault(u => u.UserName == model.UserName);

                if (user != null && (user.IsActive ?? false) && VerifyPassword(model.Password, user.PasswordHash))
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                        new Claim(ClaimTypes.Name, user.UserName),
                        new Claim(ClaimTypes.Role, user.Role.RoleName)
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    // lưu thông tin người dung(1h nếu không bấm remember,3 ngày nếu bấm)
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = model.RememberMe,
                        ExpiresUtc = model.RememberMe
                            ? DateTimeOffset.UtcNow.AddDays(3)
                            : DateTimeOffset.UtcNow.AddHours(1)
                    };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties
                    );

                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng");
            }
            return View(model);
        }


        #region Đăng kí
        // GET: Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Register model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Kiểm tra username đã tồn tại
            if (_context.Users.Any(u => u.UserName == model.UserName))
            {
                ModelState.AddModelError("UserName", "Tên đăng nhập đã tồn tại");
                return View(model);
            }

            // Kiểm tra email đã tồn tại
            if (_context.Customers.Any(c => c.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email đã được sử dụng");
                return View(model);
            }

            // Tạo user mới (role = 2 => khách hàng)
            var user = new User
            {
                UserName = model.UserName.Trim(),
                PasswordHash = HashPassword(model.Password),
                RoleId = 2,
                IsActive = true
            };
            _context.Users.Add(user);
            _context.SaveChanges();

            // Tạo customer 
            var customer = new Customer
            {
                UserId = user.UserId,
                Email = model.Email.Trim(),
                FullName = model.FullName.Trim()
            };
            _context.Customers.Add(customer);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");

            //return View(model);
        }
        #endregion
        // GET: ForgotPassword
        public IActionResult ForgotPassword()
        {
            return View();
        }
        #region Quên mật khẩu
        [HttpPost]
        public IActionResult ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email) || !IsValidEmail(email))
            {
                ModelState.AddModelError("", "Email không hợp lệ");
                return View();
            }

            // Xử lý gửi email

            return View("ForgotPasswordConfirmation");
        }

        // Hàm kiểm tra email 
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        #endregion
        // Hàm hash mật khẩu
        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        // Hàm kiểm tra password
        private bool VerifyPassword(string enteredPassword, string storedHash)
        {
            return BCrypt.Net.BCrypt.Verify(enteredPassword, storedHash);
        }

        //Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
    }
}
