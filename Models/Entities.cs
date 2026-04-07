using Microsoft.AspNetCore.Identity;

namespace ECommerceAPI.Models
{
    public class Entities
    {
        public class User
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public UserRole Role { get; set; } = UserRole.Customer;
            public string Password { get; set; }
            public ICollection<Order> Orders { get; set; } = new List<Order>();
        }

        public class Category
        {
            public int Id { get; set; }
            public string CategorieName { get; set; }
            public ICollection<Product> Products { get; set; }
        }
        public class Product
        {
            public int Id { get; set; }
            public string ProductName { get; set; }
            public decimal ProductPrice { get; set; }
            public int ProductStock { get; set; }
            public string ProductDescription { get; set; }

            // Navigation property
            public Category? Category{ get; set; }
            public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        }
        public class Order
        {
            public int Id { get; set; }
            public DateTime CreatedAt { get; set; }
            public OrderStatus Status { get; set; } = OrderStatus.Pending;
            // Navigation property
            public int? UserID { get; set; }
            public decimal Total { get; set; }
            public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        }
        public class OrderItem
        {
            public int Id { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            // Navigation properties
            public int? ProductID { get; set; }
            public int? OrderID { get; set; }
        }
        public class Cart 
        {
            public int Id { get; set; }
            public int UserID { get; set; }
            public int ProductID { get; set; }
            public int Quantity { get; set; }
        }

    }
}
