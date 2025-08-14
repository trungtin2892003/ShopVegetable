using Microsoft.AspNetCore.Mvc;

namespace ShopVegetable.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Details()
        {
            return View("Detail");
        }
    }
}
