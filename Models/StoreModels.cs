using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace MoonlitChapter.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Address> Addresses { get; set; } = new List<Address>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }

    public class Address
    {
        public int Id { get; set; }
        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
        [Required, StringLength(200)]
        public string StreetAddress { get; set; } = string.Empty;
        [Required, StringLength(80)]
        public string City { get; set; } = string.Empty;
        [Required, StringLength(20)]
        public string PostalCode { get; set; } = string.Empty;
        [Required, StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
    }

    public class Category
    {
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;
        [StringLength(300)]
        public string? Description { get; set; }
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }

    public class Author
    {
        public int Id { get; set; }
        [Required, StringLength(120)]
        public string Name { get; set; } = string.Empty;
        [StringLength(50)]
        public string Language { get; set; } = "English";
        [StringLength(300)]
        public string? Bio { get; set; }
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }

    public class Book
    {
        public int Id { get; set; }
        [Required, StringLength(150)]
        public string Title { get; set; } = string.Empty;
        [Required, StringLength(120)]
        public string Author { get; set; } = string.Empty;
        public int? AuthorId { get; set; }
        public Author? AuthorProfile { get; set; }
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required, Range(1, 100000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        [Required, Range(0, 10000)]
        public int StockQuantity { get; set; }
        public string ImageUrl { get; set; } = "/images/library1.jpeg";
        public bool IsFeatured { get; set; }
        [Required]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }

    public class CartItem
    {
        public int Id { get; set; }
        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
        [Required]
        public int BookId { get; set; }
        public Book? Book { get; set; }
        [Range(1, 100)]
        public int Quantity { get; set; }
    }

    public class Order
    {
        public int Id { get; set; }
        [Required, StringLength(30)]
        public string OrderNumber { get; set; } = string.Empty;
        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
        [Required]
        public int ShippingAddressId { get; set; }
        public Address? ShippingAddress { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        [Required, StringLength(30)]
        public string Status { get; set; } = "Pending";
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public Payment? Payment { get; set; }
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }
        public int Quantity { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
    }

    public class Payment
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        [Required, StringLength(50)]
        public string PaymentMethod { get; set; } = "Cash on Delivery";
        [Required, StringLength(30)]
        public string PaymentStatus { get; set; } = "Pending";
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public DateTime? PaidAt { get; set; }
    }

    public class Review
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }
        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
        [Range(1, 5)]
        public int Rating { get; set; }
        [Required, StringLength(500)]
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
