using System.Security.Claims;
using FashionHub.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FashionHub.ViewComponents
{
    public class CartCountViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public CartCountViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            int count = 0;
            var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId != null)
            {
                count = await _context.ShoppingCarts
                    .Where(c => c.UserId == userId && !c.IsDeleted)
                    .Select(c => (int?)c.Quantity)
                    .SumAsync() ?? 0;
            }

            return Content(count > 0 ? count.ToString() : "");
        }
    }
}