using System.ComponentModel.DataAnnotations;
using ShopVegetable.Models;

namespace ShopVegetable.Areas.Admin.DTO
{
    public class ProductDto
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Product Name is required")]
        [StringLength(100, ErrorMessage = "Product Name cannot exceed 100 characters")]
        public string ProductName { get; set; } = null!;

        [StringLength(100, ErrorMessage = "Alias Name cannot exceed 100 characters")]
        public string? AliasName { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [Display(Name = "Category")]
        public int? CategoryId { get; set; }

        [StringLength(50)]
        [Display(Name = "Unit Description")]
        public string? UnitDescription { get; set; }

        [Required(ErrorMessage = "Unit Price is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Unit Price must be a valid number")]
        [Display(Name = "Unit Price")]
        public double? UnitPrice { get; set; }

        [StringLength(255)]
        public string? Image { get; set; }

        [Required(ErrorMessage = "Manufacture Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Manufacture Date")]
        public DateTime ManufactureDate { get; set; }

        [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100")]
        public double Discount { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "View Count must be a positive number")]
        [Display(Name = "View Count")]
        public int ViewCount { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Supplier is required")]
        [Display(Name = "Supplier")]
        public int? SupplierId { get; set; }

        public Category? Category { get; set; }
        public Supplier? Supplier { get; set; }
    }
}
