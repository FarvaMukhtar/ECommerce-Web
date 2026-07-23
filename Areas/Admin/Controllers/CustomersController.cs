using ECommerce_Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_Web.Areas.Admin.Controllers
{
    public class CustomersController : AdminBaseController
    {
        private readonly IAdminService _adminService;

        public CustomersController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        // GET: /Admin/Customers?search=
        public async Task<IActionResult> Index(string? search)
        {
            var customers = await _adminService.GetCustomersAsync(search);
            ViewBag.Search = search;
            return View(customers);
        }

        // GET: /Admin/Customers/Details?email=
        public async Task<IActionResult> Details(string email)
        {
            if (string.IsNullOrEmpty(email)) return RedirectToAction(nameof(Index));

            var orders = await _adminService.GetOrdersByEmailAsync(email);
            if (!orders.Any()) return NotFound();

            ViewBag.Email = email;
            return View(orders);
        }
    }
}
