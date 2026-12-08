using System.Security.Claims;
using FashionHub.Data;
using FashionHub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FashionHub.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Challenge();

            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
                return NotFound();

            if (product.Stock < 1)
            {
                TempData["CartMessage"] = "This product is out of stock.";
                return RedirectToAction("Index", "Products");
            }

            var cartItem = await _context.ShoppingCarts
                .FirstOrDefaultAsync(c =>
                    c.UserId == userId && c.ProductId == productId);

            if (cartItem == null)
            {
                _context.ShoppingCarts.Add(new ShoppingCart
                {
                    UserId = userId,
                    ProductId = productId,
                    Quantity = 1,
                    IsDeleted = false
                });
            }
            else
            {
                var currentQuantity = cartItem.IsDeleted ? 0 : cartItem.Quantity;

                if (currentQuantity >= product.Stock)
                {
                    TempData["CartMessage"] = "No more stock is available.";
                    return RedirectToAction("Index", "Products");
                }

                cartItem.Quantity = currentQuantity + 1;
                cartItem.IsDeleted = false;
            }

            await _context.SaveChangesAsync();
            TempData["CartMessage"] = "Product added to your cart.";

            return RedirectToAction("Index", "Products");
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Challenge();

            var items = await _context.ShoppingCarts
                .AsNoTracking()
                .Include(item => item.Product)
                .Where(item => item.UserId == userId && !item.IsDeleted)
                .ToListAsync();

            return View(items);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Challenge();

            var item = await _context.ShoppingCarts
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c =>
                    c.Id == cartItemId &&
                    c.UserId == userId &&
                    !c.IsDeleted);

            if (item == null) return NotFound();

            if (quantity < 1 || item.Product == null ||
                quantity > item.Product.Stock)
            {
                TempData["CartMessage"] =
                    "Enter a quantity between 1 and the available stock.";
                return RedirectToAction(nameof(Index));
            }

            item.Quantity = quantity;
            await _context.SaveChangesAsync();

            TempData["CartMessage"] = "Quantity updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int cartItemId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Challenge();

            var item = await _context.ShoppingCarts
                .FirstOrDefaultAsync(c =>
                    c.Id == cartItemId &&
                    c.UserId == userId &&
                    !c.IsDeleted);

            if (item == null) return NotFound();

            item.IsDeleted = true;
            await _context.SaveChangesAsync();

            TempData["CartMessage"] = "Item removed from your bag.";
            return RedirectToAction(nameof(Index));
        }
    }
}