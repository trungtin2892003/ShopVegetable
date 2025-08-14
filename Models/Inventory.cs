using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopVegetable.Models;

public partial class Inventory:BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int InventoryId { get; set; }

    public int ProductId { get; set; }

    public int QuantityInStock { get; set; }

    public string? WarehouseLocation { get; set; }


    public virtual Product Product { get; set; } = null!;
}
