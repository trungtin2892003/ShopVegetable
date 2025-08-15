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
    public class CategoryController : Controller
    {
        private readonly VegetableDbContext _context;
        public CategoryController(VegetableDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Category
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int? page)
        {
            ViewBag.CurrentSort = sortOrder;
            ViewBag.NameSortParm = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.AliasSortParm = sortOrder == "Alias" ? "alias_desc" : "Alias";

            if (searchString != null) page = 1;
            else searchString = currentFilter;

            ViewBag.CurrentFilter = searchString;

            var categories = from c in _context.Categories select c;

            if (!String.IsNullOrEmpty(searchString))
            {
                categories = categories.Where(c => c.CategoryName.Contains(searchString)
                                               || c.CategoryAlias.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    categories = categories.OrderByDescending(c => c.CategoryName);
                    break;
                case "Alias":
                    categories = categories.OrderBy(c => c.CategoryAlias);
                    break;
                case "alias_desc":
                    categories = categories.OrderByDescending(c => c.CategoryAlias);
                    break;
                default:
                    categories = categories.OrderBy(c => c.CategoryName);
                    break;
            }

            int pageSize = 5;
            int pageNumber = page ?? 1;
            var list = await categories.ToListAsync();
            return View(list.ToPagedList(pageNumber, pageSize));
        }

        // GET: Details (Partial)
        public IActionResult Details(int id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null) return NotFound();
            return PartialView("_CategoryDetails", category);
        }

        // GET: Create
        public IActionResult Create() => View();

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Add(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: Edit (Partial)
        public IActionResult Edit(int id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null) return NotFound();
            return PartialView("_CategoryEdit", category);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Category category)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false });

            var existing = await _context.Categories.FindAsync(category.CategoryId);
            if (existing == null)
                return Json(new { success = false });

            existing.CategoryName = category.CategoryName;
            existing.CategoryAlias = category.CategoryAlias;
            existing.Description = category.Description;
            existing.Image = category.Image;

            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        // GET: Delete (Partial)
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null) return NotFound();
            return PartialView("_CategoryDelete", category);
        }

        // POST: Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        private bool CategoryExists(int id) => _context.Categories.Any(e => e.CategoryId == id);
    }
}
