using ECommerce_Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_Web.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET: /Orders/Success?orderNumber=ORD-...
        public async Task<IActionResult> Success(string orderNumber)
        {
            if (string.IsNullOrEmpty(orderNumber))
                return RedirectToAction("Index", "Home");

            var order = await _orderService.GetByOrderNumberAsync(orderNumber);
            if (order == null)
                return NotFound();

            return View(order);
        }
    }
}
