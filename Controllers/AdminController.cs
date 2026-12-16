using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoonlitChapter.Data;
using MoonlitChapter.Models;

namespace MoonlitChapter.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: /Admin (Dashboard Overview & Reports)
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalBooks = await _context.Books.CountAsync();
            ViewBag.TotalOrders = await _context.Orders.CountAsync();
            ViewBag.PendingOrders = await _context.Orders.CountAsync(o => o.Status == "Pending");
            ViewBag.TotalRevenue = await _context.Orders
                .Where(o => o.Status != "Cancelled")
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            ViewBag.LowStockBooks = await _context.Books
                .Where(b => b.StockQuantity <= 5)
                .OrderBy(b => b.StockQuantity)
                .ToListAsync();

            return View();
        }

        // GET: /Admin/Books (Manage Books, Writers & Categories)
        public async Task<IActionResult> Books()
        {
            var books = await _context.Books
                .Include(b => b.Category)
                .OrderByDescending(b => b.Id)
                .ToListAsync();

            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.Authors = await _context.Authors.OrderBy(a => a.Name).ToListAsync();
            return View(books);
        }

        // POST: /Admin/AddBook (Upload Image and Save New Book)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBook(Book book, IFormFile? coverImage)
        {
            if (book.AuthorId.HasValue && book.AuthorId.Value > 0)
            {
                var selectedAuthor = await _context.Authors.FindAsync(book.AuthorId.Value);
                if (selectedAuthor != null)
                {
                    book.Author = selectedAuthor.Name;
                }
            }

            if (coverImage != null && coverImage.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "books");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString("N")[..8] + Path.GetExtension(coverImage.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await coverImage.CopyToAsync(stream);
                }

                book.ImageUrl = "/images/books/" + uniqueFileName;
            }
            else if (string.IsNullOrWhiteSpace(book.ImageUrl))
            {
                book.ImageUrl = "/images/library1.jpeg";
            }

            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Book '{book.Title}' added successfully!";
            return RedirectToAction("Books");
        }

        // POST: /Admin/AddAuthor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAuthor(string name, string language, string? bio)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                _context.Authors.Add(new Author
                {
                    Name = name,
                    Language = language,
                    Bio = bio
                });
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Writer '{name}' added successfully!";
            }
            return RedirectToAction("Books");
        }

        // POST: /Admin/AddCategory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCategory(string name, string? description)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                _context.Categories.Add(new Category { Name = name, Description = description });
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Category '{name}' created.";
            }
            return RedirectToAction("Books");
        }

        // POST: /Admin/UpdateStock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStock(int id, decimal price, int stockQuantity)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                book.Price = price;
                book.StockQuantity = stockQuantity;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Updated '{book.Title}' price and stock.";
            }
            return RedirectToAction("Books");
        }

        // POST: /Admin/DeleteBook
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Book deleted successfully.";
            }
            return RedirectToAction("Books");
        }

        // GET: /Admin/Orders
        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.ShippingAddress)
                .Include(o => o.Payment)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Book)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // POST: /Admin/UpdateOrderStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(int id, string status, string paymentStatus)
        {
            var order = await _context.Orders
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order != null)
            {
                order.Status = status;
                if (order.Payment != null)
                {
                    order.Payment.PaymentStatus = paymentStatus;
                    if (paymentStatus == "Paid" && order.Payment.PaidAt == null)
                    {
                        order.Payment.PaidAt = DateTime.UtcNow;
                    }
                }
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Order #{order.OrderNumber} updated to {status}.";
            }

            return RedirectToAction("Orders");
        }
    }
}
