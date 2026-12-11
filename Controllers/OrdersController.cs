using FashionHub.Data;
using FashionHub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;
using System.Security.Claims;

namespace FashionHub.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly StripeClient _stripeClient;

        public OrdersController(
            ApplicationDbContext context,
            StripeClient stripeClient)
        {
            _context = context;
            _stripeClient = stripeClient;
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
        public async Task<IActionResult> StartCheckout(int orderId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Challenge();

            var order = await _context.Orders
                .Include(o => o.OrderStatus)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            if (order == null)
                return NotFound();

            if (order.OrderStatus?.StatusName != "Pending payment")
                return BadRequest("This order is not awaiting payment.");

            var details = await _context.OrderDetails
                .Include(d => d.Product)
                .Where(d => d.OrderId == order.Id)
                .ToListAsync();

            if (details.Count == 0 ||
                details.Any(d => d.Quantity < 1 || d.UnitPrice <= 0))
            {
                return BadRequest("The order has no payable items.");
            }

            var lineItems = details.Select(d => new SessionLineItemOptions
            {
                Quantity = d.Quantity,
                PriceData = new SessionLineItemPriceDataOptions
                {
                    Currency = "sek",
                    UnitAmount = checked((long)decimal.Round(
                        d.UnitPrice * 100m,
                        0,
                        MidpointRounding.AwayFromZero)),
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = (d.Product?.ProductName ?? $"Product #{d.ProductId}")
                            + (string.IsNullOrWhiteSpace(d.Size)
                                ? ""
                                : $" (Size {d.Size})")
                    }
                }
            }).ToList();

            // Returning to Details does not confirm a payment.
            var options = new SessionCreateOptions
            {
                Mode = "payment",
                ClientReferenceId = order.Id.ToString(),
                LineItems = lineItems,
                SuccessUrl = Url.Action(
                    "Details",
                    "Orders",
                    new { id = order.Id },
                    Request.Scheme)!,
                CancelUrl = Url.Action(
                    "Details",
                    "Orders",
                    new { id = order.Id },
                    Request.Scheme)!
            };

            var service = new SessionService(_stripeClient);
            var session = await service.CreateAsync(options);

            if (string.IsNullOrWhiteSpace(session.Id) ||
                string.IsNullOrWhiteSpace(session.Url))
            {
                return StatusCode(502, "Could not start test checkout.");
            }

            order.StripeCheckoutSessionId = session.Id;
            await _context.SaveChangesAsync();

            return Redirect(session.Url);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Place()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Challenge();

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
            await _context.SaveChangesAsync();

            foreach (var item in cartItems)
            {
                _context.OrderDetails.Add(new OrderDetail
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Size = item.Size,
                    UnitPrice = item.Product!.Price
                });

                item.IsDeleted = true;
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["OrderMessage"] =
                $"Order #{order.Id} was created. No payment has been taken.";

            return RedirectToAction(nameof(Index));
        }
    }
}