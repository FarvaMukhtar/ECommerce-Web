using ECommerce_Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_Web.Areas.Admin.Controllers
{
    public class CartsController : AdminBaseController
    {
        private readonly IAdminService _adminService;

        public CartsController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        // GET: /Admin/Carts?showAll=true
        public async Task<IActionResult> Index(bool showAll = true)
        {
            var carts = await _adminService.GetCartsAsync(includeCheckedOut: showAll);
            ViewBag.ShowAll = showAll;
            return View(carts);
        }

        // GET: /Admin/Carts/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var cart = await _adminService.GetCartByIdAsync(id);
            if (cart == null) return NotFound();
            return View(cart);
        }
    }
}
