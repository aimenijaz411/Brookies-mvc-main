using Brookies.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace Brookies.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IProductRepository _productRepository;

        public HomeController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public IActionResult Index()
        {
            var bestSellers = _productRepository.GetAll()
                .Where(p => p.ProductName == "Chocolate Cake" ||
                            p.ProductName == "Strawberry Shortcake" ||
                            p.ProductName == "Chocolate Chip Cookies")
                .ToList();

            return View(bestSellers);
        }

        public IActionResult Products()
        {
            var products = _productRepository.GetAll();
            return View(products);
        }

        public IActionResult Contact()
        {
            return View();
        }

        
    }
}
