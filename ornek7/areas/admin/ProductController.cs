using Microsoft.AspNetCore.Mvc;
using ornek7.Models;

namespace ornek7.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Computer", Price = 17000 },
                new Product { Id = 2, Name = "Logitech Keyboard", Price = 1250 },
                new Product { Id = 3, Name = "Microsoft Mouse", Price = 750 },
                new Product { Id = 4, Name = "HP Monitor", Price = 7000 },
                new Product { Id = 5, Name = "Deck", Price = 1500 },
                new Product { Id = 6, Name = "Wi-Fi", Price = 5000 },
                new Product { Id = 7, Name = "Stream Deck", Price = 2000 }
            };

            return View(products);
        }

        
        public IActionResult Create()
        {
           
            return View();
        }
    }
}