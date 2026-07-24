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

        // GET: /Shop?categoryIds=1&categoryIds=2&search=phone&minPrice=1000&inStock=true&sort=price-asc
        // Also accepts legacy single categoryId (e.g. from Home page cards).
        public async Task<IActionResult> Index(
            int[]? categoryIds,
            int? categoryId,
            string? search,
            decimal? minPrice,
            decimal? maxPrice,
            bool inStock = false,
            bool outOfStock = false,
            string sort = "featured",
            string view = "grid")
        {
            if (minPrice < 0) minPrice = 0;
            if (maxPrice < 0) maxPrice = 0;

            var selectedCategoryIds = (categoryIds ?? Array.Empty<int>())
                .Concat(categoryId.HasValue ? new[] { categoryId.Value } : Array.Empty<int>())
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            var allowedSorts = new[]
            {
                "featured", "name-asc", "name-desc", "price-asc",
                "price-desc", "date-asc", "date-desc"
            };
            if (!allowedSorts.Contains(sort, StringComparer.OrdinalIgnoreCase))
                sort = "featured";

            view = view.Equals("compact", StringComparison.OrdinalIgnoreCase) ? "compact" : "grid";

            var model = new ShopViewModel
            {
                Products = await _productService.GetProductsAsync(
                    selectedCategoryIds, search, minPrice, maxPrice, inStock, outOfStock, sort),
                Categories = await _productService.GetCategoryTreeAsync(),
                SelectedCategoryIds = selectedCategoryIds,
                SearchTerm = search,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                HighestPrice = await _productService.GetHighestPriceAsync(selectedCategoryIds, search),
                InStock = inStock,
                OutOfStock = outOfStock,
                Sort = sort,
                ViewMode = view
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
