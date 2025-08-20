using System.Linq;
using System.Threading.Tasks;
using BCrypt.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShopVegetable.Models;
using X.PagedList;
using X.PagedList.Extensions;


namespace ShopVegetable.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UsersController : Controller
    {
        private readonly VegetableDbContext _context;

        public UsersController(VegetableDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Users
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int? page)
        {
            ViewBag.CurrentSort = sortOrder;
            ViewBag.NameSortParm = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.RoleSortParm = sortOrder == "Role" ? "role_desc" : "Role";

            if (searchString != null)
                page = 1;
            else
                searchString = currentFilter;

            ViewBag.CurrentFilter = searchString;

            var users = _context.Users.Include(u => u.Role).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                users = users.Where(u => u.UserName.Contains(searchString) || u.Role.RoleName.Contains(searchString));
            }

            users = sortOrder switch
            {
                "name_desc" => users.OrderByDescending(u => u.UserName),
                "Role" => users.OrderBy(u => u.Role.RoleName),
                "role_desc" => users.OrderByDescending(u => u.Role.RoleName),
                _ => users.OrderBy(u => u.UserId)
            };

            int pageSize = 10;
            int pageNumber = page ?? 1;

            var list = await users.ToListAsync();

            return View(list.ToPagedList(pageNumber, pageSize));
        }

        // GET: Admin/Users/Create
        public IActionResult Create()
        {
            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName");
            return View();
        }

        // POST: Admin/Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(User user)
        {
            if (ModelState.IsValid)
            {
                _context.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName", user.RoleId);
            return View(user);
        }

        // GET: Admin/Users/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null) return NotFound();

            return PartialView("Details", user);
        }

        // GET: Admin/Users/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _context.Users
                                     .Include(u => u.Role)
                                     .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null)
            {
                return NotFound();
            }

            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName", user.RoleId);
            return PartialView("Edit", user);
        }

        // POST: Admin/Users/Edit
        // POST: Admin/Users/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromForm] User user)
        {
            // Bỏ qua validate mặc định
            ModelState.Remove("UserName");
            ModelState.Remove("PasswordHash");
            ModelState.Remove("Role");
            ModelState.Remove("RoleId");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                              .Select(e => e.ErrorMessage).ToList();
                return Json(new { success = false, message = string.Join(" ", errors) });
            }

            // --- Validate RoleId thủ công ---
            if (user.RoleId <= 0)
            {
                return Json(new { success = false, message = "Vui lòng chọn Role." });
            }

            var existingUser = await _context.Users.FindAsync(user.UserId);
            if (existingUser == null)
            {
                return Json(new { success = false, message = "User Not Found" });
            }

            // --- Check Email khi Role = Employee ---
            var role = await _context.Roles.FindAsync(user.RoleId);
            if (role != null && role.RoleName == "Employee")
            {
                if (string.IsNullOrWhiteSpace(user.UserName) ||
                    !System.Text.RegularExpressions.Regex.IsMatch(user.UserName, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    return Json(new { success = false, message = "UserName phải là email hợp lệ khi Role = Employee." });
                }
            }

            // --- Update UserName nếu có nhập mới ---
            if (!string.IsNullOrWhiteSpace(user.UserName))
            {
                existingUser.UserName = user.UserName;
            }

            // --- Update Role ---
            existingUser.RoleId = user.RoleId;

            // --- Update IsActive ---
            existingUser.IsActive = user.IsActive;

            // --- Update Password chỉ khi có nhập mới ---
            if (!string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                existingUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
            }

            try
            {
                _context.Update(existingUser);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Users.Any(u => u.UserId == user.UserId))
                {
                    return Json(new { success = false, message = "User not found." });
                }
                throw;
            }
        }
        // GET: Admin/Users/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null) return NotFound();

            return PartialView("Delete", user);
        }

        // POST: Admin/Users/DeleteConfirmed
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return Json(new { success = false, message = "User not found." });

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }
        //check Email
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

    }
}
