using Microsoft.EntityFrameworkCore;
using static ECommerceAPI.Models.Entities;

namespace ECommerceAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Models.Entities.User> Users { get; set; }
        public DbSet<Models.Entities.Category> Categories { get; set; }
        public DbSet<Models.Entities.Product> Products { get; set; }
        public DbSet<Models.Entities.Order> Orders { get; set; }
        public DbSet<Models.Entities.OrderItem> OrderItems { get; set; }
        public DbSet<Models.Entities.Cart> Carts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Store ENUM as STRING (Best Practice)
            modelBuilder.Entity<User>()
                .Property(x => x.Role)
                .HasConversion<string>();

            modelBuilder.Entity<Order>()
                .Property(x => x.Status)
                .HasConversion<string>();
        }
    }
}
