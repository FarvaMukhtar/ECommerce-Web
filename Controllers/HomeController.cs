using System.Diagnostics;
using ECommerce_Web.Models;
using ECommerce_Web.Models.ViewModels;
using ECommerce_Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;

        public HomeController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomeViewModel
            {
                FeaturedProducts = await _productService.GetFeaturedAsync(12),
                Categories = await _productService.GetCategoryTreeAsync()
            };
            return View(model);
        }

        public IActionResult Privacy() => View();

        public IActionResult About() => View();

        public IActionResult Faq() => View();

        public IActionResult Shipping() => View();

        public IActionResult Returns() => View();

        [HttpGet]
        public IActionResult Contact() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(string name, string email, string message)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(message))
            {
                TempData["ContactError"] = "Please fill in your name, email and message.";
                return View();
            }

            TempData["ContactSuccess"] = "Thank you for reaching out! We'll get back to you soon.";
            return RedirectToAction(nameof(Contact));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
