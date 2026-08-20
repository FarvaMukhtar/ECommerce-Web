using ECommerce_Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_Web.Areas.Admin.Controllers
{
    public class ReviewsController : AdminBaseController
    {
        private readonly IReviewService _reviewService;
        private readonly IWebHostEnvironment _environment;

        public ReviewsController(IReviewService reviewService, IWebHostEnvironment environment)
        {
            _reviewService = reviewService;
            _environment = environment;
        }

        // GET: /Admin/Reviews?search=
        public async Task<IActionResult> Index(string? search)
        {
            var reviews = await _reviewService.GetAllAsync(search);
            ViewBag.Search = search;
            return View(reviews);
        }

        // GET: /Admin/Reviews/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var review = await _reviewService.GetByIdAsync(id);
            if (review == null)
                return NotFound();

            return View(review);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _reviewService.GetByIdAsync(id);
            if (review == null)
                return NotFound();

            foreach (var media in review.Media)
                DeleteLocalMedia(media.MediaUrl);

            await _reviewService.DeleteAsync(id);
            TempData["AdminMessage"] = "Review deleted.";
            return RedirectToAction(nameof(Index));
        }

        private void DeleteLocalMedia(string? mediaUrl)
        {
            if (string.IsNullOrWhiteSpace(mediaUrl))
                return;

            if (!mediaUrl.StartsWith("/media/reviews/", StringComparison.OrdinalIgnoreCase))
                return;

            var fileName = Path.GetFileName(mediaUrl);
            var filePath = Path.Combine(_environment.WebRootPath, "media", "reviews", fileName);
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }
    }
}
