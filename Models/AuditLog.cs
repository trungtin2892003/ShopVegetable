using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ShopVegetable.Models;

public partial class AuditLog
{
    [Key]
    public int LogId { get; set; }

    public string? TableName { get; set; }

    public string? RecordId { get; set; }

    public string? Action { get; set; }

    public string? ChangedBy { get; set; }

    public DateTime? ChangeDate { get; set; }

    public string? OldData { get; set; }

    public string? NewData { get; set; }
}
