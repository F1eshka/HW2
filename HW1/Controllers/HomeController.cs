using Microsoft.AspNetCore.Mvc;
using HW1.Models;
using HW1.Services.Identity;

namespace HW1.Controllers
{
    public class HomeController : Controller
    {
        private readonly IIdentityService _identityService;

        public HomeController(IIdentityService identityService)
        {
            _identityService = identityService;
        }


        [HttpGet("/demo")]
        public IActionResult Demo()
        {
            var products = new List<Product>
            {
                new() { Name = "Ноутбук ASUS",         Price = 32999.00m, Quantity = 5  },
                new() { Name = "Мишка Logitech",       Price = 799.50m,   Quantity = 18 },
                new() { Name = "Клавіатура HyperX",    Price = 1599.00m,  Quantity = 9  },
                new() { Name = "Монітор Samsung 27\"", Price = 8999.99m,  Quantity = 4  },
            };
            return View(products);
        }


        [HttpGet("/identity")]
        public IActionResult Identity()
        {
            var ids = new List<long>();
            for (int i = 0; i < 10; i++)
                ids.Add(_identityService.GenerateId());
            return View(ids);
        }

        [HttpPost("/identity/new")]
        public IActionResult GenerateNew()
        {
            var ids = new List<long>();
            for (int i = 0; i < 10; i++)
                ids.Add(_identityService.GenerateId());
            return View("Identity", ids);
        }

        public IActionResult Index() => View();
        public IActionResult Privacy() => View();
    }
}
