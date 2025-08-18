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
    public class RolesController : Controller
    {
        private readonly VegetableDbContext _context;

        public RolesController(VegetableDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Roles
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

            var roles = from r in _context.Roles select r;

            if (!string.IsNullOrEmpty(searchString))
            {
                roles = roles.Where(r => r.RoleName.Contains(searchString) || r.Description.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    roles = roles.OrderByDescending(r => r.RoleName);
                    break;
                case "CreatedDate":
                    roles = roles.OrderBy(r => r.CreatedDate);
                    break;
                case "created_desc":
                    roles = roles.OrderByDescending(r => r.CreatedDate);
                    break;
                default:
                    roles = roles.OrderBy(r => r.RoleName);
                    break;
            }

            int pageSize = 5;
            int pageNumber = page ?? 1;
            var list = await roles.ToListAsync();

            return View(list.ToPagedList(pageNumber, pageSize));
        }

        // GET: Details (Partial)
        public IActionResult Details(int id)
        {
            var role = _context.Roles.FirstOrDefault(r => r.RoleId == id);
            if (role == null) return NotFound();
            return PartialView("_RoleDetails", role);
        }

        // GET: Create
        public IActionResult Create() => View();

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Role role)
        {
            if (ModelState.IsValid)
            {
                role.CreatedDate = DateTime.Now;
                _context.Add(role);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(role);
        }

        // GET: Edit (Partial)
        public IActionResult Edit(int id)
        {
            var role = _context.Roles.FirstOrDefault(r => r.RoleId == id);
            if (role == null) return NotFound();
            return PartialView("_RoleEdit", role);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Role role)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false });

            var existing = await _context.Roles.FindAsync(role.RoleId);
            if (existing == null)
                return Json(new { success = false });

            existing.RoleName = role.RoleName;
            existing.Description = role.Description;
            existing.UpdateDate = DateTime.Now;
            // existing.UpdateBy = role.UpdateBy; // nếu có thông tin người cập nhật

            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        // GET: Delete (Partial)
        public IActionResult Delete(int id)
        {
            var role = _context.Roles.FirstOrDefault(r => r.RoleId == id);
            if (role == null) return NotFound();
            return PartialView("_RoleDelete", role);
        }

        // POST: Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return NotFound();

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        private bool RoleExists(int id) => _context.Roles.Any(e => e.RoleId == id);
    }
}
