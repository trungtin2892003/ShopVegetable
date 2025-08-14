using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopVegetable.Models
{
    [NotMapped]
    public class BaseModel
    {
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string? CreatedBy { get; set; }

        public DateTime UpdateDate { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string? UpdateBy { get; set; }
    }
}
