using Microsoft.AspNetCore.Mvc;

namespace ShopVegetable.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Checkout()
        {
            return View("Checkout");
        }

    }
}
