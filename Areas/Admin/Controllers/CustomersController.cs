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
    public class CustomersController : Controller
    {
        private readonly VegetableDbContext _context;

        public CustomersController(VegetableDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Customers
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int? page)
        {
            ViewBag.CurrentSort = sortOrder;
            ViewBag.NameSortParm = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.CreatedSortParm = sortOrder == "CreatedDate" ? "created_desc" : "CreatedDate";

            if (searchString != null)
                page = 1;
            else
                searchString = currentFilter;

            ViewBag.CurrentFilter = searchString;

            var customers = _context.Customers.Include(c => c.User).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                customers = customers.Where(c =>
                    c.FullName.Contains(searchString) ||
                    c.Email.Contains(searchString) ||
                    (c.Phone != null && c.Phone.Contains(searchString)));
            }

            customers = sortOrder switch
            {
                "name_desc" => customers.OrderByDescending(c => c.FullName),
                "CreatedDate" => customers.OrderBy(c => c.CreatedDate),
                "created_desc" => customers.OrderByDescending(c => c.CreatedDate),
                _ => customers.OrderBy(c => c.FullName),
            };

            int pageSize = 5;
            int pageNumber = page ?? 1;

            var list = await customers.ToListAsync();
            return View(list.ToPagedList(pageNumber, pageSize));
        }

        // GET: Admin/Customers/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _context.Customers
                .Include(c => c.User)
                .FirstOrDefaultAsync(m => m.CustomerId == id);

            if (customer == null) return NotFound();

            return PartialView("Details", customer);
        }

        // GET: Admin/Customers/Edit/5 (trả về PartialView cho modal)
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();

            return PartialView("Edit", customer);
        }

        // POST: Admin/Customers/Edit (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind("CustomerId,FullName,Gender,BirthDate,Phone,Email,IsActive,Address")] Customer customer)
        {

            var id = customer.CustomerId;

            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Dữ liệu không hợp lệ." });

            var existingCustomer = await _context.Customers.FindAsync(id);
            if (existingCustomer == null)
                return Json(new { success = false, message = "Không tìm thấy khách hàng." });

            try
            {
                existingCustomer.FullName = customer.FullName;
                existingCustomer.Gender = customer.Gender;
                existingCustomer.BirthDate = customer.BirthDate;
                existingCustomer.Phone = customer.Phone;
                existingCustomer.Email = customer.Email;
                existingCustomer.IsActive = customer.IsActive;
                existingCustomer.Address = customer.Address;
                existingCustomer.UpdateDate = DateTime.Now;

                _context.Update(existingCustomer);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        customerId = existingCustomer.CustomerId,
                        fullName = existingCustomer.FullName,
                        gender = existingCustomer.Gender,
                        birthDate = existingCustomer.BirthDate.ToString("dd/MM/yyyy"),
                        phone = existingCustomer.Phone,
                        email = existingCustomer.Email,
                        isActive = existingCustomer.IsActive,
                        address = existingCustomer.Address
                    }
                });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CustomerExists(id))
                    return Json(new { success = false, message = "Khách hàng không tồn tại." });
                throw;
            }
        }

        // GET: Admin/Customers/Delete/5 (trả về PartialView cho modal)
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers
                .Include(c => c.User)
                .FirstOrDefaultAsync(m => m.CustomerId == id);

            if (customer == null) return NotFound();

            return PartialView("Delete", customer);
        }

        // POST: Admin/Customers/DeleteConfirmed (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer == null)
                return Json(new { success = false, message = "Không tìm thấy khách hàng." });

            // TÙY CHÍNH: Có xóa luôn User không?
            // Khuyến nghị: KHÔNG xóa User ở màn Admin/Customers,
            // để tránh xóa tài khoản đăng nhập. Nếu bạn muốn xóa kèm,
            // nạp Include(c => c.User) và _context.Users.Remove(customer.User);

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        private bool CustomerExists(int id)
        {
            return _context.Customers.Any(e => e.CustomerId == id);
        }
    }
}
