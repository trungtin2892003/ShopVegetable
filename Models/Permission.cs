using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopVegetable.Models;

public partial class Permission:BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int PermissionId { get; set; }

    public int RoleId { get; set; }

    public string ModuleName { get; set; } = null!;

    public bool? CanView { get; set; }

    public bool? CanCreate { get; set; }

    public bool? CanUpdate { get; set; }

    public bool? CanDelete { get; set; }


    public virtual Role Role { get; set; } = null!;
}
