using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopVegetable.Models;

public partial class Voucher:BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int VoucherId { get; set; }

    public string Code { get; set; } = null!;

    public string? DiscountType { get; set; }

    public double DiscountValue { get; set; }

    public int? Quantity { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public bool? IsActive { get; set; }


    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
