using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoonlitChapter.Data;
using MoonlitChapter.Models;

namespace MoonlitChapter.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Cart
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var items = await _context.CartItems
                .Include(c => c.Book)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            ViewBag.Addresses = await _context.Addresses
                .Where(a => a.UserId == userId)
                .ToListAsync();

            return View(items);
        }

        // POST: /Cart/Add
        [HttpPost]
        public async Task<IActionResult> Add(int bookId, int quantity = 1)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return RedirectToAction("Login", "Account");

            var book = await _context.Books.FindAsync(bookId);
            if (book == null || book.StockQuantity < quantity)
            {
                TempData["Error"] = "Book is out of stock or requested quantity is unavailable.";
                return RedirectToAction("Index", "Books");
            }

            var existingItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.BookId == bookId);

            if (existingItem != null)
            {
                existingItem.Quantity = Math.Min(existingItem.Quantity + quantity, book.StockQuantity);
            }
            else
            {
                _context.CartItems.Add(new CartItem
                {
                    UserId = userId,
                    BookId = bookId,
                    Quantity = quantity
                });
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = $"'{book.Title}' added to your cart.";
            return RedirectToAction("Index");
        }

        // POST: /Cart/UpdateQuantity
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int id, int quantity)
        {
            var item = await _context.CartItems.Include(c => c.Book).FirstOrDefaultAsync(c => c.Id == id);
            if (item != null && item.Book != null)
            {
                if (quantity <= 0)
                {
                    _context.CartItems.Remove(item);
                }
                else if (quantity <= item.Book.StockQuantity)
                {
                    item.Quantity = quantity;
                }
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        // POST: /Cart/Remove
        [HttpPost]
        public async Task<IActionResult> Remove(int id)
        {
            var item = await _context.CartItems.FindAsync(id);
            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        // POST: /Cart/Checkout (Cash on Delivery)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(int? addressId, string? streetAddress, string? city, string? postalCode, string? phoneNumber)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return RedirectToAction("Login", "Account");

            var cartItems = await _context.CartItems
                .Include(c => c.Book)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (!cartItems.Any())
            {
                return RedirectToAction("Index");
            }

            // Use existing address or create a new one during checkout
            int finalAddressId;
            if (addressId.HasValue && addressId.Value > 0)
            {
                finalAddressId = addressId.Value;
            }
            else if (!string.IsNullOrWhiteSpace(streetAddress) && !string.IsNullOrWhiteSpace(city))
            {
                var newAddress = new Address
                {
                    UserId = userId,
                    StreetAddress = streetAddress,
                    City = city,
                    PostalCode = postalCode ?? "00000",
                    PhoneNumber = phoneNumber ?? "N/A",
                    IsDefault = true
                };
                _context.Addresses.Add(newAddress);
                await _context.SaveChangesAsync();
                finalAddressId = newAddress.Id;
            }
            else
            {
                TempData["Error"] = "Please select or enter a delivery address.";
                return RedirectToAction("Index");
            }

            // Validate stock and calculate total
            decimal total = 0;
            foreach (var item in cartItems)
            {
                if (item.Book == null || item.Book.StockQuantity < item.Quantity)
                {
                    TempData["Error"] = $"Insufficient stock for '{item.Book?.Title}'.";
                    return RedirectToAction("Index");
                }
                total += item.Book.Price * item.Quantity;
            }

            // Create Order with unique OrderNumber
            var order = new Order
            {
                OrderNumber = "MC-" + DateTime.UtcNow.ToString("yyyyMMdd") + "-" + Random.Shared.Next(1000, 9999),
                UserId = userId,
                ShippingAddressId = finalAddressId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = total,
                Status = "Pending"
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Create OrderItems and reduce stock
            foreach (var item in cartItems)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    BookId = item.BookId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Book!.Price
                });
                item.Book.StockQuantity -= item.Quantity;
            }

            // Create Cash on Delivery Payment record
            _context.Payments.Add(new Payment
            {
                OrderId = order.Id,
                PaymentMethod = "Cash on Delivery",
                PaymentStatus = "Pending",
                Amount = total
            });

            // Clear Shopping Cart
            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Order {order.OrderNumber} placed successfully via Cash on Delivery!";
            return RedirectToAction("Index", "Orders");
        }
    }
}
