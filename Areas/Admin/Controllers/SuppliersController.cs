using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList;
using ShopVegetable.Models;
using X.PagedList.Extensions;

namespace ShopVegetable.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SuppliersController : Controller
    {
        private readonly VegetableDbContext _context;

        public SuppliersController(VegetableDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Suppliers
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int? page)
        {
            ViewBag.CurrentSort = sortOrder;
            ViewBag.NameSortParm = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.EmailSortParm = sortOrder == "Email" ? "email_desc" : "Email";

            if (searchString != null) page = 1;
            else searchString = currentFilter;

            ViewBag.CurrentFilter = searchString;

            var suppliers = from s in _context.Suppliers select s;

            if (!string.IsNullOrEmpty(searchString))
            {
                suppliers = suppliers.Where(s => s.CompanyName.Contains(searchString)
                                              || s.Email.Contains(searchString)
                                              || s.ContactName.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    suppliers = suppliers.OrderByDescending(s => s.CompanyName);
                    break;
                case "Email":
                    suppliers = suppliers.OrderBy(s => s.Email);
                    break;
                case "email_desc":
                    suppliers = suppliers.OrderByDescending(s => s.Email);
                    break;
                default:
                    suppliers = suppliers.OrderBy(s => s.CompanyName);
                    break;
            }

            int pageSize = 5;
            int pageNumber = page ?? 1;
            var list = await suppliers.ToListAsync();
            return View(list.ToPagedList(pageNumber, pageSize));
        }

        // GET: Details (Partial)
        public IActionResult Details(int id)
        {
            var supplier = _context.Suppliers.FirstOrDefault(s => s.SupplierId == id);
            if (supplier == null) return NotFound();
            return PartialView("_SupplierDetail", supplier);
        }

        // GET: Create
        public IActionResult Create() => View();

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Supplier supplier)
        {
            if (ModelState.IsValid)
            {
                _context.Add(supplier);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(supplier);
        }

        // GET: Edit (Partial)
        public IActionResult Edit(int id)
        {
            var supplier = _context.Suppliers.FirstOrDefault(s => s.SupplierId == id);
            if (supplier == null) return NotFound();
            return PartialView("_SupplierEdit", supplier);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Supplier supplier)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false });

            var existing = await _context.Suppliers.FindAsync(supplier.SupplierId);
            if (existing == null)
                return Json(new { success = false });

            existing.CompanyName = supplier.CompanyName;
            existing.Logo = supplier.Logo;
            existing.ContactName = supplier.ContactName;
            existing.Email = supplier.Email;
            existing.Phone = supplier.Phone;
            existing.Address = supplier.Address;
            existing.Description = supplier.Description;
            existing.CreatedDate = supplier.CreatedDate;
            existing.CreatedBy = supplier.CreatedBy;
            existing.UpdateDate = supplier.UpdateDate;
            existing.UpdateBy = supplier.UpdateBy;

            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        // GET: Delete (Partial)
        public IActionResult Delete(int id)
        {
            var supplier = _context.Suppliers.FirstOrDefault(s => s.SupplierId == id);
            if (supplier == null) return NotFound();
            return PartialView("_SupplierDelete", supplier);
        }

        // POST: Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null) return NotFound();

            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        private bool SupplierExists(int id) => _context.Suppliers.Any(e => e.SupplierId == id);
    }
}
