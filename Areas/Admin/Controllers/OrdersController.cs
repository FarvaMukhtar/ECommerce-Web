using ECommerce_Web.Models.Entities;
using ECommerce_Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_Web.Areas.Admin.Controllers
{
    public class OrdersController : AdminBaseController
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET: /Admin/Orders?search=&status=
        public async Task<IActionResult> Index(string? search, OrderStatus? status)
        {
            var orders = await _orderService.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                orders = orders
                    .Where(o => o.CustomerName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                                o.OrderNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                                o.Email.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                                o.Phone.Contains(term))
                    .ToList();
            }

            if (status.HasValue)
                orders = orders.Where(o => o.Status == status.Value).ToList();

            ViewBag.Search = search;
            ViewBag.Status = status;
            return View(orders);
        }

        // GET: /Admin/Orders/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null) return NotFound();
            return View(order);
        }

        // POST: /Admin/Orders/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
        {
            await _orderService.UpdateStatusAsync(id, status);
            TempData["AdminMessage"] = "Order status updated.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
