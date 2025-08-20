using System.Linq;
using System.Threading.Tasks;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShopVegetable.Areas.Admin.DTO;
using ShopVegetable.Models;
using X.PagedList;
using X.PagedList.Extensions;

namespace ShopVegetable.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        private readonly VegetableDbContext _context;

        public ProductsController(VegetableDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Products
        public async Task<IActionResult> Index(int? page, string? search)
        {
            var query = _context.Products
                                .Include(p => p.Category)
                                .Include(p => p.Supplier)
                                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.ProductName.Contains(search));
            }

            int pageSize = 5;
            int pageNumber = page ?? 1;
            var list = await query.OrderBy(p=>p.ProductId).ToListAsync();
            // Chuyển danh sách Product sang ProductDto
            var dtolist = list.Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                ProductName=p.ProductName,
                AliasName = p.AliasName,
                CategoryId=p.CategoryId,
                UnitDescription=p.UnitDescription,
                UnitPrice = p.UnitPrice,
                Image=p.Image,
                ManufactureDate = p.ManufactureDate,
                Discount=p.Discount,
                ViewCount=p.ViewCount,
                Description = p.Description,
                SupplierId = p.SupplierId,
                Category = p.Category,   
                Supplier = p.Supplier    
            }).ToList();       
            var pagedList = dtolist.ToPagedList(pageNumber, pageSize);

            ViewBag.SearchString = search;
            return View(pagedList);
        }

        // GET: Admin/Products/Create
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View(new ProductDto());
        }

        // POST: Admin/Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductDto dto)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Category and Supplier must be selected");
                await LoadDropdowns(dto.CategoryId, dto.SupplierId);
                return View(dto);
            }

            try
            {
                // Map DTO sang Entity
                var product = new Product
                {
                    ProductName = dto.ProductName,
                    AliasName = dto.AliasName,
                    CategoryId = dto.CategoryId.Value,
                    UnitDescription = dto.UnitDescription,
                    UnitPrice = dto.UnitPrice,
                    Image = dto.Image,
                    ManufactureDate = dto.ManufactureDate,
                    Discount = dto.Discount,
                    ViewCount = dto.ViewCount,
                    Description = dto.Description,
                    SupplierId = dto.SupplierId.Value
                };
                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error: {ex.Message}");
                //ModelState.AddModelError("", "Error occurred while creating product");
                ViewData["Category"] = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "CategoryName");
                ViewData["Suppliers"] = new SelectList(await _context.Suppliers.ToListAsync(), "SupplierId", "CompanyName");
                return View(dto);
            }
        }


        // GET: Admin/Products/Details/5 (Partial)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                                        .Include(p => p.Category)
                                        .Include(p => p.Supplier)
                                        .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null) return NotFound();
            // Map DTO tra ve Partial view
            var dto = new ProductDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                AliasName = product.AliasName,
                CategoryId = product.CategoryId,
                UnitDescription = product.UnitDescription,
                UnitPrice = product.UnitPrice,
                Image = product.Image,
                ManufactureDate = product.ManufactureDate,
                Discount = product.Discount,
                ViewCount = product.ViewCount,
                Description = product.Description,
                SupplierId = product.SupplierId
            };


            return PartialView("Details", dto);
        }

        // GET: Admin/Products/Edit/5 (Partial)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            // Map sang DTO
            var dto = new ProductDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                AliasName = product.AliasName,
                CategoryId = product.CategoryId,
                UnitDescription = product.UnitDescription,
                UnitPrice = product.UnitPrice,
                Image = product.Image,
                ManufactureDate = product.ManufactureDate,
                Discount = product.Discount,
                ViewCount = product.ViewCount,
                Description = product.Description,
                SupplierId = product.SupplierId
            };
           await LoadDropdowns(dto.CategoryId, dto.SupplierId);
            return PartialView("Edit", dto);
        }

        // POST: Admin/Products/Edit/5 (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductDto dto)
        {
            if (id != dto.ProductId)
                return Json(new { success = false, message = "Product ID mismatch" });

            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                    return Json(new { success = false, message = "Product not found" });

                // Map DTO -> Entity
                product.ProductName = dto.ProductName;
                product.AliasName = dto.AliasName;
                product.CategoryId = dto.CategoryId.Value;
                product.UnitDescription = dto.UnitDescription;
                product.UnitPrice = dto.UnitPrice;
                product.Image = dto.Image;
                product.ManufactureDate = dto.ManufactureDate;
                product.Discount = dto.Discount;
                product.ViewCount = dto.ViewCount;
                product.Description = dto.Description;
                product.SupplierId = dto.SupplierId.Value;
                _context.Update(product);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(dto.ProductId))
                    return Json(new { success = false, message = "Product not found" });
                else
                    throw;
            }
        }

        // GET: Admin/Products/Delete/5 (Partial)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                                        .Include(p => p.Category)
                                        .Include(p => p.Supplier)
                                        .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null) return NotFound();
            var dto = new ProductDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                AliasName = product.AliasName,
                CategoryId = product.CategoryId,
                UnitDescription = product.UnitDescription,
                UnitPrice = product.UnitPrice,
                Image = product.Image,
                ManufactureDate = product.ManufactureDate,
                Discount = product.Discount,
                ViewCount = product.ViewCount,
                Description = product.Description,
                SupplierId = product.SupplierId
            };

            return PartialView("Delete", dto);
        }

        // POST: Admin/Products/DeleteConfirmed (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true });
        }

        private async Task LoadDropdowns(int? categoryId = null, int? supplierId = null)
        {
            ViewBag.Categories = new SelectList(
                    await _context.Categories.ToListAsync(),
                    "CategoryId",
                    "CategoryName",
                    categoryId);

            ViewBag.Suppliers = new SelectList(
                await _context.Suppliers.ToListAsync(),
                "SupplierId",
                "CompanyName",
                supplierId);
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(p => p.ProductId == id);
        }
    }
}
