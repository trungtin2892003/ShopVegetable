using Microsoft.EntityFrameworkCore;
using ShopVegetable.Models;

namespace ShopVegetable.Data
{
    public class DbVegetable : DbContext
    {
        public DbVegetable(DbContextOptions<DbVegetable> options)
            : base(options)
        {
        }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<OrderStatus> OrderStatuses { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Shipper> Shippers { get; set; }
        public DbSet<Supplier> Supplies { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Voucher> Vouchers { get; set; }
        public DbSet<User> AppUsers { get; set; }
    }
}
