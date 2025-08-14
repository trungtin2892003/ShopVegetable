using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ShopVegetable.Models;

namespace ShopVegetable.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Error()
        {
            return View("Error");
        }
        public IActionResult Contact()
        {
            return View("Contact");
        }
    }
}
