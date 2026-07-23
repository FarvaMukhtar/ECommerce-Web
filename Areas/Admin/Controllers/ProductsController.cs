using ECommerce_Web.Models.Entities;
using ECommerce_Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ECommerce_Web.Areas.Admin.Controllers
{
    public class ProductsController : AdminBaseController
    {
        private const long MaxImageSize = 5 * 1024 * 1024;
        private static readonly HashSet<string> AllowedImageExtensions =
            new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(
            IProductService productService,
            ICategoryService categoryService,
            IWebHostEnvironment environment)
        {
            _productService = productService;
            _categoryService = categoryService;
            _environment = environment;
        }

        // GET: /Admin/Products
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllAsync();
            return View(products);
        }

        // GET: /Admin/Products/Create
        public async Task<IActionResult> Create()
        {
            await PopulateCategoriesAsync();
            return View(new Product());
        }

        // POST: /Admin/Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
        {
            ValidateImage(imageFile);

            if (!ModelState.IsValid)
            {
                await PopulateCategoriesAsync(product.CategoryId);
                return View(product);
            }

            if (imageFile is { Length: > 0 })
                product.ImageUrl = await SaveImageAsync(imageFile);

            await _productService.CreateAsync(product);
            TempData["AdminMessage"] = $"Product \"{product.Name}\" created.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Products/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null) return NotFound();

            await PopulateCategoriesAsync(product.CategoryId);
            return View(product);
        }

        // POST: /Admin/Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product product, IFormFile? imageFile)
        {
            var existing = await _productService.GetByIdAsync(product.Id);
            if (existing == null) return NotFound();

            product.ImageUrl = existing.ImageUrl;
            ValidateImage(imageFile);

            if (!ModelState.IsValid)
            {
                await PopulateCategoriesAsync(product.CategoryId);
                return View(product);
            }

            var oldImageUrl = product.ImageUrl;
            if (imageFile is { Length: > 0 })
                product.ImageUrl = await SaveImageAsync(imageFile);

            await _productService.UpdateAsync(product);

            if (imageFile is { Length: > 0 })
                DeleteLocalImage(oldImageUrl);

            TempData["AdminMessage"] = $"Product \"{product.Name}\" updated.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/Products/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _productService.DeleteAsync(id);
            TempData["AdminMessage"] = "Product deleted.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateCategoriesAsync(int? selectedId = null)
        {
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedId);
        }

        private void ValidateImage(IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0) return;

            var extension = Path.GetExtension(imageFile.FileName);
            if (!AllowedImageExtensions.Contains(extension))
                ModelState.AddModelError("imageFile", "Select a JPG, JPEG, PNG, GIF, or WEBP image.");

            if (imageFile.Length > MaxImageSize)
                ModelState.AddModelError("imageFile", "The image must be 5 MB or smaller.");

            if (string.IsNullOrWhiteSpace(imageFile.ContentType) ||
                !imageFile.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                ModelState.AddModelError("imageFile", "The selected file is not a valid image.");
        }

        private async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "products");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(imageFile.FileName).ToLowerInvariant()}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return $"/images/products/{fileName}";
        }

        private void DeleteLocalImage(string? imageUrl)
        {
            const string localPrefix = "/images/products/";
            if (string.IsNullOrWhiteSpace(imageUrl) ||
                !imageUrl.StartsWith(localPrefix, StringComparison.OrdinalIgnoreCase))
                return;

            var fileName = Path.GetFileName(imageUrl);
            var filePath = Path.Combine(_environment.WebRootPath, "images", "products", fileName);
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }
    }
}
