using FashionHub.Data;
using FashionHub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace FashionHub.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? q)
        {
            ViewBag.SearchTerm = q;

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();

                ViewData["SearchResults"] = await _context.Products
                    .Include(p => p.Category)
                    .Where(p =>
                        p.ProductName.Contains(term) ||
                        (p.Brand != null && p.Brand.Contains(term)) ||
                        (p.Description != null && p.Description.Contains(term)) ||
                        (p.Category != null &&
                         p.Category.CategoryName.Contains(term)))
                    .ToListAsync();
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}