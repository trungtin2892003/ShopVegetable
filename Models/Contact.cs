using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopVegetable.Models;

public partial class Contact:BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ContactId { get; set; }

    public int CustomerId { get; set; }

    public string ContactName { get; set; } = null!;

    public string? Phone { get; set; }

    public string AddressLine { get; set; } = null!;

    public string? AddressType { get; set; }

    public string? ReceiverName { get; set; }

    public string? Notes { get; set; }

    public bool? IsDefault { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
