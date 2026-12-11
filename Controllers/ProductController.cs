using Microsoft.AspNetCore.Mvc;
using FashionHub.Data;
using FashionHub.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using FashionHub.Services;
namespace FashionHub.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CurrencyService _currencyService;

        public ProductsController(
            ApplicationDbContext context,
            CurrencyService currencyService)
        {
            _context = context;
            _currencyService = currencyService;
        }

        // Customer Product Pages
        public async Task<IActionResult> Index(string? q)
        {
            var products = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();

                products = products.Where(p =>
                    p.ProductName.Contains(term) ||
                    p.Brand.Contains(term) ||
                    (p.Description != null && p.Description.Contains(term)) ||
                    (p.Category != null && p.Category.CategoryName.Contains(term)));
            }

            ViewBag.SearchTerm = q;
            ViewData["EurRate"] = await _currencyService.GetSekToEurRateAsync();

            return View(await products.ToListAsync());
        }

        public async Task<IActionResult> Dresses()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Category != null &&
                            p.Category.CategoryName == "Dresses")
                .ToListAsync();

            return View(products);
        }

        public async Task<IActionResult> Bags()
        {
            var bags = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Category != null &&
                            p.Category.CategoryName == "Bags")
                .ToListAsync();

            return View(bags);
        }

        public async Task<IActionResult> Shoes()
        {
            var shoes = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Category != null &&
                            p.Category.CategoryName == "Shoes")
                .ToListAsync();

            return View(shoes);
        }

        public async Task<IActionResult> Watches()
        {
            var watches = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Category != null &&
                            p.Category.CategoryName == "Watch")
                .ToListAsync();

            return View(watches);
        }

        public async Task<IActionResult> Accessories()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Category != null &&
                            p.Category.CategoryName == "Accessories")
                .ToListAsync();

            return View(products);
        }

        public async Task<IActionResult> NewArrivals()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsNewArrival)
                .OrderByDescending(p => p.Id)
                .ToListAsync();

            return View(products);
        }

        public async Task<IActionResult> Jackets()
        {
            var jackets = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Category != null &&
                            p.Category.CategoryName == "Jackets")
                .ToListAsync();

            return View(jackets);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // ADMIN PRODUCT LIST
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> AdminProducts()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .ToListAsync();

            return View(products);
        }

        // CREATE PRODUCT (GET)
        [Authorize(Roles = "Admin")]

        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        // CREATE PRODUCT (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(AdminProducts));
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }

        // EDIT PRODUCT (GET)
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Categories = _context.Categories.ToList();

            return View(product);
        }

        // EDIT PRODUCT (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Update(product);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(AdminProducts));
            }

            ViewBag.Categories = _context.Categories.ToList();

            return View(product);
        }

        // DELETE PRODUCT (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(AdminProducts));
        }
    }
}