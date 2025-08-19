using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopVegetable.Models;

public partial class Customer:BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }
     [NotMapped]
    public string? Password { get; set; }

    public string FullName { get; set; } = null!;

    public bool Gender { get; set; }

    public DateTime BirthDate { get; set; }

    public string? Phone { get; set; }

    public string Email { get; set; } = null!;

    public string? Avatar { get; set; }

    public bool IsActive { get; set; }

    public string? RandomKey { get; set; }

    public string? Address { get; set; }


    public int? UserId { get; set; }

    public virtual ICollection<Contact> Contacts { get; set; } = new List<Contact>();

    public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual User? User { get; set; }
}
