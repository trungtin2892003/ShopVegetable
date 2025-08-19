using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopVegetable.Models;
using X.PagedList;
using X.PagedList.Extensions;

namespace ShopVegetable.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EmployeesController : Controller
    {
        private readonly VegetableDbContext _context;

        public EmployeesController(VegetableDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Employees
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int? page)
        {
            ViewBag.CurrentSort = sortOrder;
            ViewBag.NameSortParm = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.EmailSortParm = sortOrder == "Email" ? "email_desc" : "Email";

            if (searchString != null) page = 1;
            else searchString = currentFilter;

            ViewBag.CurrentFilter = searchString;

            var employees = _context.Employees.Include(e => e.User).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                employees = employees.Where(e => e.FullName.Contains(searchString) || e.Email.Contains(searchString));
            }

            employees = sortOrder switch
            {
                "name_desc" => employees.OrderByDescending(e => e.FullName),
                "Email" => employees.OrderBy(e => e.Email),
                "email_desc" => employees.OrderByDescending(e => e.Email),
                _ => employees.OrderBy(e => e.EmployeeId),
            };

            int pageSize = 10;
            int pageNumber = page ?? 1;
            var list = await employees.ToListAsync();
            return View(list.ToPagedList(pageNumber, pageSize));
        }

        // GET: Admin/Employees/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Employees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FullName,Email,Password")] Employee employee)
        {
            if (!ModelState.IsValid)
                return View(employee);

            // Kiểm tra email trùng trong Users
            if (await _context.Users.AnyAsync(u => u.UserName == employee.Email))
            {
                ModelState.AddModelError("Email", "Email đã tồn tại. Vui lòng chọn email khác.");
                return View(employee);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // --- Tạo User ---
                var user = new User
                {
                    UserName = employee.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(employee.Password),
                    RoleId = 3, 
                    IsActive = true,
                    CreatedDate = DateTime.Now
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // --- Tạo Employee liên kết User ---
                employee.UserId = user.UserId;
                employee.Password = null;
                employee.CreatedDate = DateTime.Now;

                _context.Employees.Add(employee);
                await _context.SaveChangesAsync();

                // Commit transaction
                await transaction.CommitAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", "Có lỗi xảy ra khi tạo Employee.");
                return View(employee);
            }
        }

        // GET: Admin/Employees/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        // POST: Admin/Employees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EmployeeId,FullName,Email,Password")] Employee employee)
        {
            if (id != employee.EmployeeId) return NotFound();
            if (!ModelState.IsValid) return View(employee);

            try
            {
                var existing = await _context.Employees.Include(e => e.User).FirstOrDefaultAsync(e => e.EmployeeId == id);
                if (existing == null) return NotFound();

                existing.FullName = employee.FullName;
                existing.Email = employee.Email;
                existing.UpdateDate = DateTime.Now;

                // Cập nhật User tương ứng
                if (existing.User != null)
                {
                    existing.User.UserName = employee.Email;
                    if (!string.IsNullOrEmpty(employee.Password))
                        existing.User.PasswordHash = BCrypt.Net.BCrypt.HashPassword(employee.Password);
                }

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Employees.Any(e => e.EmployeeId == id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Employees/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.Include(e => e.User).FirstOrDefaultAsync(e => e.EmployeeId == id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        // POST: Admin/Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.Include(e => e.User).FirstOrDefaultAsync(e => e.EmployeeId == id);
            if (employee != null)
            {
                if (employee.User != null) _context.Users.Remove(employee.User); 
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(int id) => _context.Employees.Any(e => e.EmployeeId == id);
    }
}
