using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoonlitChapter.Data;
using MoonlitChapter.Models;

namespace MoonlitChapter.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrdersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Orders
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var orders = await _context.Orders
                .Include(o => o.ShippingAddress)
                .Include(o => o.Payment)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Book)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // POST: /Orders/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = _userManager.GetUserId(User);
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Book)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order != null && (order.Status == "Pending" || order.Status == "Confirmed"))
            {
                order.Status = "Cancelled";
                foreach (var item in order.OrderItems)
                {
                    if (item.Book != null)
                    {
                        item.Book.StockQuantity += item.Quantity;
                    }
                }
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Order {order.OrderNumber} has been cancelled.";
            }

            return RedirectToAction("Index");
        }

        // POST: /Orders/AddReview
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int bookId, int rating, string comment)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return RedirectToAction("Login", "Account");

            if (!string.IsNullOrWhiteSpace(comment) && rating >= 1 && rating <= 5)
            {
                _context.Reviews.Add(new Review
                {
                    BookId = bookId,
                    UserId = userId,
                    Rating = rating,
                    Comment = comment,
                    CreatedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thank you! Your review has been submitted.";
            }

            return RedirectToAction("Details", "Books", new { id = bookId });
        }
    }
}
