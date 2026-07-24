using ECommerce_Web.Models.Entities;
using ECommerce_Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ECommerce_Web.Areas.Admin.Controllers
{
    public class ProductsController : AdminBaseController
    {
        private const long MaxImageSize = 5 * 1024 * 1024;
        private const long MaxVideoSize = 100 * 1024 * 1024;
        private const long MaxRequestSize = 600 * 1024 * 1024;
        private static readonly HashSet<string> AllowedImageExtensions =
            new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".jfif", ".png", ".gif", ".webp" };
        private static readonly HashSet<string> AllowedVideoExtensions =
            new(StringComparer.OrdinalIgnoreCase) { ".mp4", ".webm", ".ogv", ".mov" };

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
        [RequestSizeLimit(MaxRequestSize)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxRequestSize)]
        public async Task<IActionResult> Create(Product product, List<IFormFile>? mediaFiles)
        {
            var files = mediaFiles?.Where(f => f.Length > 0).ToList() ?? new();
            ValidateMediaFiles(files);

            if (!ModelState.IsValid)
            {
                await PopulateCategoriesAsync(product.CategoryId);
                return View(product);
            }

            for (var index = 0; index < files.Count; index++)
            {
                var media = await SaveMediaAsync(files[index], index);
                product.Media.Add(media);
            }

            product.ImageUrl = product.Media
                .FirstOrDefault(m => m.MediaType == ProductMediaType.Image)?.MediaUrl;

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
        [RequestSizeLimit(MaxRequestSize)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxRequestSize)]
        public async Task<IActionResult> Edit(
            Product product,
            List<IFormFile>? mediaFiles,
            List<int>? removeMediaIds)
        {
            var existing = await _productService.GetByIdAsync(product.Id);
            if (existing == null) return NotFound();

            var files = mediaFiles?.Where(f => f.Length > 0).ToList() ?? new();
            ValidateMediaFiles(files);

            if (!ModelState.IsValid)
            {
                // Redisplay current gallery if validation fails.
                product.ImageUrl = existing.ImageUrl;
                product.Media = existing.Media.OrderBy(m => m.SortOrder).ToList();
                await PopulateCategoriesAsync(product.CategoryId);
                return View(product);
            }

            var removeIds = (removeMediaIds ?? new()).ToHashSet();
            var removedMedia = existing.Media.Where(m => removeIds.Contains(m.Id)).ToList();
            foreach (var media in removedMedia)
                existing.Media.Remove(media);

            var nextSortOrder = existing.Media.Count == 0
                ? 0
                : existing.Media.Max(m => m.SortOrder) + 1;

            foreach (var file in files)
            {
                existing.Media.Add(await SaveMediaAsync(file, nextSortOrder));
                nextSortOrder++;
            }

            product.ImageUrl = existing.Media
                .OrderBy(m => m.SortOrder)
                .FirstOrDefault(m => m.MediaType == ProductMediaType.Image)?.MediaUrl;

            await _productService.UpdateAsync(product);

            foreach (var media in removedMedia)
                DeleteLocalMedia(media.MediaUrl);

            TempData["AdminMessage"] = $"Product \"{product.Name}\" updated.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/Products/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null) return NotFound();

            await _productService.DeleteAsync(id);

            foreach (var media in product.Media)
                DeleteLocalMedia(media.MediaUrl);

            if (!product.Media.Any(m => m.MediaUrl == product.ImageUrl))
                DeleteLocalMedia(product.ImageUrl);

            TempData["AdminMessage"] = "Product deleted.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateCategoriesAsync(int? selectedId = null)
        {
            var tree = await _productService.GetCategoryTreeAsync();
            var items = new List<SelectListItem>();

            foreach (var main in tree)
            {
                var group = new SelectListGroup { Name = main.Name };
                items.Add(new SelectListItem
                {
                    Value = main.Id.ToString(),
                    Text = $"{main.Name} (general)",
                    Group = group,
                    Selected = selectedId == main.Id
                });

                foreach (var sub in main.SubCategories)
                {
                    items.Add(new SelectListItem
                    {
                        Value = sub.Id.ToString(),
                        Text = sub.Name,
                        Group = group,
                        Selected = selectedId == sub.Id
                    });
                }
            }

            ViewBag.Categories = items;
        }

        private void ValidateMediaFiles(IEnumerable<IFormFile> files)
        {
            foreach (var file in files)
            {
                var extension = Path.GetExtension(file.FileName);
                var isImage = AllowedImageExtensions.Contains(extension);
                var isVideo = AllowedVideoExtensions.Contains(extension);

                if (!isImage && !isVideo)
                {
                    ModelState.AddModelError(
                        "mediaFiles",
                        $"{file.FileName}: select a JPG, JPEG, JFIF, PNG, GIF, WEBP, MP4, WEBM, OGV, or MOV file.");
                    continue;
                }

                if (isImage && file.Length > MaxImageSize)
                {
                    ModelState.AddModelError("mediaFiles", $"{file.FileName}: images must be 5 MB or smaller.");
                    continue;
                }

                if (isVideo && file.Length > MaxVideoSize)
                {
                    ModelState.AddModelError("mediaFiles", $"{file.FileName}: videos must be 100 MB or smaller.");
                    continue;
                }

                // Some browsers/OS send empty or generic Content-Type; trust the extension first.
                if (!string.IsNullOrWhiteSpace(file.ContentType) &&
                    !string.Equals(file.ContentType, "application/octet-stream", StringComparison.OrdinalIgnoreCase))
                {
                    var expectedPrefix = isImage ? "image/" : "video/";
                    if (!file.ContentType.StartsWith(expectedPrefix, StringComparison.OrdinalIgnoreCase))
                    {
                        ModelState.AddModelError(
                            "mediaFiles",
                            $"{file.FileName}: the file content does not match a valid {(isImage ? "image" : "video")} type.");
                    }
                }
            }
        }

        private async Task<ProductMedia> SaveMediaAsync(IFormFile file, int sortOrder)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "media", "products");
            Directory.CreateDirectory(uploadsFolder);

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            // JFIF is JPEG — store as .jpg for better browser compatibility.
            if (extension == ".jfif")
                extension = ".jpg";

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return new ProductMedia
            {
                MediaUrl = $"/media/products/{fileName}",
                MediaType = AllowedImageExtensions.Contains(Path.GetExtension(file.FileName))
                    ? ProductMediaType.Image
                    : ProductMediaType.Video,
                OriginalFileName = Path.GetFileName(file.FileName),
                SortOrder = sortOrder
            };
        }

        private void DeleteLocalMedia(string? mediaUrl)
        {
            if (string.IsNullOrWhiteSpace(mediaUrl))
                return;

            var isNewMedia = mediaUrl.StartsWith("/media/products/", StringComparison.OrdinalIgnoreCase);
            var isLegacyImage = mediaUrl.StartsWith("/images/products/", StringComparison.OrdinalIgnoreCase);
            if (!isNewMedia && !isLegacyImage) return;

            var folder = isNewMedia ? "media" : "images";
            var fileName = Path.GetFileName(mediaUrl);
            var filePath = Path.Combine(_environment.WebRootPath, folder, "products", fileName);
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }
    }
}
