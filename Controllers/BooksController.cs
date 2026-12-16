using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoonlitChapter.Data;

namespace MoonlitChapter.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Books (Supports Search, Category Filter, and Price Sorting)
        public async Task<IActionResult> Index(string? search, int? categoryId, string? sortOrder)
        {
            var query = _context.Books
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(b =>
                    b.Title.Contains(search) ||
                    b.Author.Contains(search) ||
                    b.Description.Contains(search));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(b => b.CategoryId == categoryId.Value);
            }

            query = sortOrder switch
            {
                "price_asc" => query.OrderBy(b => b.Price),
                "price_desc" => query.OrderByDescending(b => b.Price),
                _ => query.OrderBy(b => b.Title)
            };

            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.CurrentSearch = search;
            ViewBag.CurrentCategory = categoryId;
            ViewBag.CurrentSort = sortOrder;
            ViewBag.PageHeading = "All Books";

            return View(await query.ToListAsync());
        }

        // GET: /Books/English
        public async Task<IActionResult> English()
        {
            var books = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .Where(b => b.Category != null && b.Category.Name.Contains("English"))
                .ToListAsync();

            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.CurrentCategory = 1;
            ViewBag.PageHeading = "English Novels";

            return View("Index", books);
        }

        // GET: /Books/Urdu
        public async Task<IActionResult> Urdu()
        {
            var books = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .Where(b => b.Category != null && b.Category.Name.Contains("Urdu"))
                .ToListAsync();

            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.CurrentCategory = 2;
            ViewBag.PageHeading = "Urdu Novels";

            return View("Index", books);
        }

        // GET: /Books/Authors
        public async Task<IActionResult> Authors()
        {
            var authors = await _context.Authors
                .Include(a => a.Books)
                .OrderBy(a => a.Language)
                .ThenBy(a => a.Name)
                .ToListAsync();

            return View(authors);
        }

        // GET: /Books/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }
    }
}
