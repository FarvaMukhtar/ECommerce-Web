using ECommerce_Web.Models.ViewModels;
using ECommerce_Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_Web.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly IEmailService _emailService;

        public CheckoutController(ICartService cartService, IOrderService orderService, IEmailService emailService)
        {
            _cartService = cartService;
            _orderService = orderService;
            _emailService = emailService;
        }

        // GET: /Checkout
        public IActionResult Index()
        {
            var cart = _cartService.GetCart();
            if (!cart.Items.Any())
            {
                TempData["CartMessage"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            var model = new CheckoutViewModel { Cart = cart };
            return View(model);
        }

        // POST: /Checkout/PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            var cart = _cartService.GetCart();
            if (!cart.Items.Any())
                return RedirectToAction("Index", "Cart");

            model.Cart = cart;

            if (!ModelState.IsValid)
                return View("Index", model);

            var order = await _orderService.CreateOrderAsync(model, cart);
            _cartService.MarkCheckedOut(model.CustomerName);
            _cartService.Clear();

            // Sending through Gmail takes a few seconds, so it must not delay the
            // redirect — a slow response made customers click "Place Order" twice.
            _emailService.QueueOrderNotificationToAdmin(order);

            return RedirectToAction("Success", "Orders", new { orderNumber = order.OrderNumber });
        }
    }
}
