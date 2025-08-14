using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopVegetable.Models;

public partial class Topic:BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int TopicId { get; set; }

    public string TopicName { get; set; } = null!;

    public string? Alias { get; set; }

    public string? Description { get; set; }

    public int? ParentId { get; set; }


    public virtual ICollection<Topic> InverseParent { get; set; } = new List<Topic>();

    public virtual Topic? Parent { get; set; }
}
