using System.Text;
using FashionHub.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;

namespace FashionHub.Controllers
{
    [AllowAnonymous]
    public class StripeWebhookController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<StripeWebhookController> _logger;

        public StripeWebhookController(
            ApplicationDbContext context,
            IConfiguration configuration,
            ILogger<StripeWebhookController> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        [HttpPost("/stripe/webhook")]
        public async Task<IActionResult> Receive()
        {
            var webhookSecret = _configuration["Stripe:WebhookSecret"];

            if (string.IsNullOrWhiteSpace(webhookSecret))
            {
                _logger.LogError("Stripe webhook secret is not configured.");
                return StatusCode(500);
            }

            string payload;
            using (var reader = new StreamReader(
                Request.Body, Encoding.UTF8))
            {
                payload = await reader.ReadToEndAsync();
            }

            var signature = Request.Headers["Stripe-Signature"].ToString();

            Event stripeEvent;
            try
            {
                // Do not process an event unless its signature is valid.
                stripeEvent = EventUtility.ConstructEvent(
                    payload,
                    signature,
                    webhookSecret,
                    throwOnApiVersionMismatch: false);
            }
            catch (StripeException)
            {
                return BadRequest();
            }

            if (stripeEvent.Type != "checkout.session.completed")
                return Ok();

            if (stripeEvent.Data.Object is not Session session ||
                session.PaymentStatus != "paid")
                return Ok();

            var order = await _context.Orders
                .Include(o => o.OrderStatus)
                .FirstOrDefaultAsync(o =>
                    o.StripeCheckoutSessionId == session.Id);

            // Ignore sessions that do not belong to a FashionHub order.
            if (order == null ||
                session.ClientReferenceId != order.Id.ToString())
                return Ok();

            // A repeated webhook must not process the same order twice.
            if (order.OrderStatus?.StatusName == "Paid")
                return Ok();

            if (order.OrderStatus?.StatusName != "Pending payment" ||
                !string.Equals(session.Currency, "sek",
                    StringComparison.OrdinalIgnoreCase))
                return Ok();

            var details = await _context.OrderDetails
                .Where(d => d.OrderId == order.Id)
                .ToListAsync();

            if (details.Count == 0)
                return Ok();

            var expectedOre = checked((long)decimal.Round(
                details.Sum(d => d.UnitPrice * d.Quantity) * 100m,
                0,
                MidpointRounding.AwayFromZero));

            if (session.AmountTotal != expectedOre)
            {
                _logger.LogError(
                    "Stripe amount does not match order {OrderId}.",
                    order.Id);
                return StatusCode(500);
            }

            var paidStatus = await _context.OrderStatus
                .FirstOrDefaultAsync(s => s.StatusName == "Paid");

            if (paidStatus == null)
                return StatusCode(500);

            order.OrderStatusId = paidStatus.Id;
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}