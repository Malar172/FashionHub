using Microsoft.AspNetCore.Mvc;

namespace FashionHub.Controllers
{
    public class AdminProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}