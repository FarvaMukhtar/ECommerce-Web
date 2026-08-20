using ECommerce_Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_Web.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IProductService _productService;

        public CartController(ICartService cartService, IProductService productService)
        {
            _cartService = cartService;
            _productService = productService;
        }

        // GET: /Cart
        public IActionResult Index()
        {
            return View(_cartService.GetCart());
        }

        // GET: /Cart/Drawer — HTML fragment for the sidebar
        [HttpGet]
        public IActionResult Drawer()
        {
            return PartialView("_CartDrawer", _cartService.GetCart());
        }

        // GET: /Cart/Summary — badge count + totals for AJAX
        [HttpGet]
        public IActionResult Summary()
        {
            var cart = _cartService.GetCart();
            return Json(new
            {
                itemCount = cart.TotalQuantity,
                subtotal = cart.Subtotal,
                shipping = cart.ShippingFee,
                total = cart.Total
            });
        }

        // POST: /Cart/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, int quantity = 1, bool buyNow = false)
        {
            var product = await _productService.GetByIdAsync(productId);
            if (product == null)
                return NotFound();

            _cartService.AddToCart(product, quantity);

            if (buyNow)
                return RedirectToAction("Index", "Checkout");

            TempData["CartMessage"] = $"\"{product.Name}\" added to your cart.";
            TempData["OpenCartSidebar"] = "1";

            var referer = Request.Headers.Referer.ToString();
            if (!string.IsNullOrWhiteSpace(referer) && Uri.TryCreate(referer, UriKind.Absolute, out var uri))
            {
                var local = uri.PathAndQuery;
                if (!string.IsNullOrEmpty(local) && !local.StartsWith("/Cart", StringComparison.OrdinalIgnoreCase))
                    return Redirect(local);
            }

            return RedirectToAction("Index", "Shop");
        }

        // POST: /Cart/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(int productId, int quantity)
        {
            _cartService.UpdateQuantity(productId, quantity);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/UpdateAjax — used by sidebar +/- controls
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateAjax(int productId, int quantity)
        {
            _cartService.UpdateQuantity(productId, quantity);
            return PartialView("_CartDrawer", _cartService.GetCart());
        }

        // POST: /Cart/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            _cartService.RemoveItem(productId);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/RemoveAjax — used by sidebar Remove link
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveAjax(int productId)
        {
            _cartService.RemoveItem(productId);
            return PartialView("_CartDrawer", _cartService.GetCart());
        }

        // POST: /Cart/Clear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            _cartService.Clear();
            return RedirectToAction(nameof(Index));
        }
    }
}
