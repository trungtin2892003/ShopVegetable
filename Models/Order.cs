using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopVegetable.Models;

public partial class Order:BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; } 

    public int? ContactId { get; set; }

    public DateTime OrderDate { get; set; }

    public DateTime? RequiredDate { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public string ShippingMethod { get; set; } = null!;

    public double ShippingFee { get; set; }

    public int StatusId { get; set; }

    public int EmployeeId { get; set; }

    public string? Note { get; set; }


    public int? VoucherId { get; set; }

    public int? ShipperId { get; set; }

    public virtual Contact? Contact { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Employee? Employee { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual Shipper? Shipper { get; set; }

    public virtual OrderStatus Status { get; set; } = null!;

    public virtual Voucher? Voucher { get; set; }
}
