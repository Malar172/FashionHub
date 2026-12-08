using FashionHub.Data;
using FashionHub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FashionHub.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Challenge();

            var orders = await _context.Orders
                .AsNoTracking()
                .Include(order => order.OrderStatus)
                .Where(order => order.UserId == userId)
                .OrderByDescending(order => order.CreateDate)
                .ToListAsync();

            return View(orders);
        }
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Challenge();

            // Check both the order number AND its owner.
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderStatus)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
                return NotFound();

            var details = await _context.OrderDetails
                .AsNoTracking()
                .Include(d => d.Product)
                .Where(d => d.OrderId == order.Id)
                .ToListAsync();

            ViewData["OrderDetails"] = details;
            return View(order);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Place()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Challenge();

            // One transaction keeps the order, details, and cart change together.
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var cartItems = await _context.ShoppingCarts
                .Include(item => item.Product)
                .Where(item => item.UserId == userId && !item.IsDeleted)
                .ToListAsync();

            if (cartItems.Count == 0)
            {
                TempData["CartMessage"] = "Your bag is empty.";
                return RedirectToAction("Index", "Cart");
            }

            if (cartItems.Any(item =>
                item.Product == null ||
                item.Quantity < 1 ||
                item.Quantity > item.Product.Stock))
            {
                TempData["CartMessage"] =
                    "An item is unavailable or exceeds available stock. Review your bag.";
                return RedirectToAction("Index", "Cart");
            }

            var pendingStatus = await _context.OrderStatus
                .FirstOrDefaultAsync(status =>
                    status.StatusName == "Pending payment");

            if (pendingStatus == null)
            {
                TempData["CartMessage"] =
                    "Ordering is temporarily unavailable. Please try again later.";
                return RedirectToAction("Index", "Cart");
            }

            var order = new Order
            {
                UserId = userId,
                CreateDate = DateTime.UtcNow,
                OrderStatusId = pendingStatus.Id,
                OrderStatus = pendingStatus
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync(); // Gives the order its Id.

            foreach (var item in cartItems)
            {
                _context.OrderDetails.Add(new OrderDetail
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product!.Price // Snapshot of today's SEK price.
                });

                item.IsDeleted = true; // Clear this user's placed items from the bag.
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["OrderMessage"] =
                $"Order #{order.Id} was created. No payment has been taken.";

            return RedirectToAction(nameof(Index));
        }
    }
}
