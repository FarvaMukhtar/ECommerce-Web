using System.Security.Claims;
using ECommerce_Web.Models.Entities;
using ECommerce_Web.Models.ViewModels;
using ECommerce_Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_Web.Controllers
{
    public class ShopController : Controller
    {
        private static readonly HashSet<string> AllowedImageExtensions =
            new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".jfif", ".png", ".gif", ".webp" };

        private static readonly HashSet<string> AllowedVideoExtensions =
            new(StringComparer.OrdinalIgnoreCase) { ".mp4", ".webm", ".ogv", ".mov" };

        private const long MaxImageSize = 5 * 1024 * 1024;
        private const long MaxVideoSize = 100 * 1024 * 1024;
        private const int MaxMediaFiles = 6;

        private readonly IProductService _productService;
        private readonly IReviewService _reviewService;
        private readonly IWebHostEnvironment _environment;

        public ShopController(
            IProductService productService,
            IReviewService reviewService,
            IWebHostEnvironment environment)
        {
            _productService = productService;
            _reviewService = reviewService;
            _environment = environment;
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

            return View(await BuildDetailsViewModelAsync(product));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(
            [Bind(Prefix = nameof(ProductDetailsViewModel.ReviewForm))] ProductReviewFormViewModel model)
        {
            var product = await _productService.GetByIdAsync(model.ProductId);
            if (product == null)
                return NotFound();

            var files = (model.MediaFiles ?? new List<IFormFile>())
                .Where(f => f != null && f.Length > 0)
                .ToList();

            if (files.Count > MaxMediaFiles)
            {
                ModelState.AddModelError(
                    "ReviewForm.MediaFiles",
                    $"You can upload up to {MaxMediaFiles} files.");
            }

            ValidateMediaFiles(files);

            if (!ModelState.IsValid)
            {
                var details = await BuildDetailsViewModelAsync(product);
                details.ReviewForm = model;
                return View("Details", details);
            }

            int? customerAccountId = null;
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Customer"))
            {
                var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(idValue, out var parsed))
                    customerAccountId = parsed;
            }

            var review = new ProductReview
            {
                ProductId = model.ProductId,
                CustomerAccountId = customerAccountId,
                ReviewerName = string.IsNullOrWhiteSpace(model.ReviewerName)
                    ? "Anonymous"
                    : model.ReviewerName.Trim(),
                Title = model.Title.Trim(),
                Email = model.Email.Trim(),
                Rating = model.Rating,
                Comment = model.Comment.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            for (var i = 0; i < files.Count; i++)
                review.Media.Add(await SaveReviewMediaAsync(files[i], i));

            await _reviewService.CreateAsync(review);
            TempData["ReviewMessage"] = "Thank you! Your review has been submitted.";
            return RedirectToAction(nameof(Details), new { id = model.ProductId });
        }

        private async Task<ProductDetailsViewModel> BuildDetailsViewModelAsync(Product product)
        {
            var reviews = await _reviewService.GetByProductIdAsync(product.Id);

            var form = new ProductReviewFormViewModel
            {
                ProductId = product.Id,
                Rating = 5,
                Title = product.Name
            };

            // Prefill name/email when a customer is already logged in.
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Customer"))
            {
                form.ReviewerName = User.Identity?.Name ?? string.Empty;
                form.Email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
            }

            return new ProductDetailsViewModel
            {
                Product = product,
                Reviews = reviews,
                AverageRating = reviews.Count == 0 ? 0 : reviews.Average(r => r.Rating),
                ReviewForm = form
            };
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
                        "ReviewForm.MediaFiles",
                        $"{file.FileName}: select a JPG, JPEG, JFIF, PNG, GIF, WEBP, MP4, WEBM, OGV, or MOV file.");
                    continue;
                }

                if (isImage && file.Length > MaxImageSize)
                {
                    ModelState.AddModelError("ReviewForm.MediaFiles", $"{file.FileName}: images must be 5 MB or smaller.");
                    continue;
                }

                if (isVideo && file.Length > MaxVideoSize)
                {
                    ModelState.AddModelError("ReviewForm.MediaFiles", $"{file.FileName}: videos must be 100 MB or smaller.");
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(file.ContentType) &&
                    !string.Equals(file.ContentType, "application/octet-stream", StringComparison.OrdinalIgnoreCase))
                {
                    var expectedPrefix = isImage ? "image/" : "video/";
                    if (!file.ContentType.StartsWith(expectedPrefix, StringComparison.OrdinalIgnoreCase))
                    {
                        ModelState.AddModelError(
                            "ReviewForm.MediaFiles",
                            $"{file.FileName}: the file content does not match a valid {(isImage ? "image" : "video")} type.");
                    }
                }
            }
        }

        private async Task<ProductReviewMedia> SaveReviewMediaAsync(IFormFile file, int sortOrder)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "media", "reviews");
            Directory.CreateDirectory(uploadsFolder);

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (extension == ".jfif")
                extension = ".jpg";

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return new ProductReviewMedia
            {
                MediaUrl = $"/media/reviews/{fileName}",
                MediaType = AllowedImageExtensions.Contains(Path.GetExtension(file.FileName))
                    ? ProductMediaType.Image
                    : ProductMediaType.Video,
                OriginalFileName = Path.GetFileName(file.FileName),
                SortOrder = sortOrder
            };
        }
    }
}
