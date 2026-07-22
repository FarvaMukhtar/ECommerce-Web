using ECommerce_Web.Models.ViewModels;
using ECommerce_Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_Web.Controllers
{
    public class ShopController : Controller
    {
        private readonly IProductService _productService;

        public ShopController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: /Shop?categoryId=1&search=phone
        public async Task<IActionResult> Index(int? categoryId, string? search)
        {
            var model = new ShopViewModel
            {
                Products = await _productService.GetProductsAsync(categoryId, search),
                Categories = await _productService.GetCategoriesAsync(),
                SelectedCategoryId = categoryId,
                SearchTerm = search
            };
            return View(model);
        }

        // GET: /Shop/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            return View(product);
        }
    }
}
