using ECommerce_Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_Web.Areas.Admin.Controllers
{
    public class CustomerAccountsController : AdminBaseController
    {
        private readonly ApplicationDbContext _db;

        public CustomerAccountsController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search = null)
        {
            var query = _db.CustomerAccounts.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(c =>
                    c.FullName.Contains(term) ||
                    c.Email.Contains(term));
            }

            var accounts = await query
                .OrderByDescending(c => c.LastLoginAt ?? c.CreatedAt)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.TotalAccounts = await _db.CustomerAccounts.CountAsync();
            ViewBag.LoggedInAccounts = await _db.CustomerAccounts.CountAsync(c => c.LoginCount > 0);

            return View(accounts);
        }
    }
}
