using System.Security.Claims;
using ECommerce_Web.Areas.Admin.Models;
using ECommerce_Web.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        private readonly IConfiguration _config;

        public AccountController(IConfiguration config)
        {
            _config = config;
        }

        // GET: /Admin/Account/Login
        [HttpGet]
        public async Task<IActionResult> Login(string? returnUrl = null)
        {
            var adminSession = await HttpContext.AuthenticateAsync(AuthSchemes.Admin);
            if (adminSession.Succeeded)
                return RedirectToAction("Index", "Dashboard");

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // POST: /Admin/Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var adminUser = _config["AdminSettings:Username"];
            var adminPass = _config["AdminSettings:Password"];

            if (model.Username == adminUser && model.Password == adminPass)
            {
                var claims = new List<Claim>
                {
                    new(ClaimTypes.Name, model.Username),
                    new(ClaimTypes.Role, "Admin")
                };

                var identity = new ClaimsIdentity(claims, AuthSchemes.Admin);
                await HttpContext.SignInAsync(
                    AuthSchemes.Admin,
                    new ClaimsPrincipal(identity),
                    new AuthenticationProperties
                    {
                        IsPersistent = true,
                        AllowRefresh = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddHours(1)
                    });

                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    return Redirect(model.ReturnUrl);

                return RedirectToAction("Index", "Dashboard");
            }

            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(model);
        }

        // POST: /Admin/Account/Logout
        [HttpPost]
        [Authorize(AuthenticationSchemes = AuthSchemes.Admin)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(AuthSchemes.Admin);
            return RedirectToAction("Login");
        }

        // GET: /Admin/Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied() => View("Login", new LoginViewModel());
    }
}
