using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoonlitChapter.Data;

namespace MoonlitChapter.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var featuredBooks = await _context.Books
                .Include(b => b.Category)
                .Where(b => b.IsFeatured)
                .Take(8)
                .ToListAsync();

            return View(featuredBooks);
        }

        public async Task<IActionResult> About()
        {
            ViewBag.TotalBooks = await _context.Books.CountAsync();
            ViewBag.TotalAuthors = await _context.Authors.CountAsync();
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(string fullName, string email, string subject, string message)
        {
            TempData["Success"] = $"Thank you, {fullName}! Your message has been received. We will reply shortly.";
            return RedirectToAction("Contact");
        }

        public IActionResult Privacy() => View();
    }
}
