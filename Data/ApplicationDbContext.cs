using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MoonlitChapter.Models;

namespace MoonlitChapter.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Book> Books => Set<Book>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Review> Reviews => Set<Review>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure Order foreign keys without multiple cascade paths
            builder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Order>()
                .HasOne(o => o.ShippingAddress)
                .WithMany()
                .HasForeignKey(o => o.ShippingAddressId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed initial book categories
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "English Novels", Description = "Classic and modern English stories." },
                new Category { Id = 2, Name = "Urdu Novels", Description = "Celebrated Urdu literature and fiction." }
            );

            // Seed initial sample books
            builder.Entity<Book>().HasData(
                new Book
                {
                    Id = 1,
                    Title = "The Midnight Library",
                    Author = "Matt Haig",
                    Description = "Between life and death there is a library where every book offers a chance to try another life.",
                    Price = 1850,
                    StockQuantity = 25,
                    ImageUrl = "/images/library1.jpeg",
                    IsFeatured = true,
                    CategoryId = 1
                },
                new Book
                {
                    Id = 2,
                    Title = "Pride and Prejudice",
                    Author = "Jane Austen",
                    Description = "A classic romantic novel exploring manners, marriage, and society.",
                    Price = 1450,
                    StockQuantity = 30,
                    ImageUrl = "/images/library2.jpeg",
                    IsFeatured = true,
                    CategoryId = 1
                },
                new Book
                {
                    Id = 3,
                    Title = "Peer-e-Kamil",
                    Author = "Umera Ahmed",
                    Description = "An inspiring spiritual journey exploring faith, purpose, and transformation.",
                    Price = 1600,
                    StockQuantity = 20,
                    ImageUrl = "/images/library3.jpeg",
                    IsFeatured = true,
                    CategoryId = 2
                },
                new Book
                {
                    Id = 4,
                    Title = "Jannat Kay Pattay",
                    Author = "Nemrah Ahmed",
                    Description = "A gripping story of courage, self-discovery, and resilience.",
                    Price = 1750,
                    StockQuantity = 18,
                    ImageUrl = "/images/library4.jpeg",
                    IsFeatured = true,
                    CategoryId = 2
                }
            );
        }
    }
}
