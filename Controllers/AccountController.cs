using System.Security.Claims;
using ECommerce_Web.Data;
using ECommerce_Web.Models.Entities;
using ECommerce_Web.Models.ViewModels;
using ECommerce_Web.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IPasswordHasher<CustomerAccount> _passwordHasher;

        public AccountController(
            ApplicationDbContext db,
            IPasswordHasher<CustomerAccount> passwordHasher)
        {
            _db = db;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction(nameof(Index));

            return View(new CustomerLoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(CustomerLoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var normalizedEmail = NormalizeEmail(model.Email);
            var account = await _db.CustomerAccounts
                .FirstOrDefaultAsync(c => c.NormalizedEmail == normalizedEmail);

            if (account == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }

            var result = _passwordHasher.VerifyHashedPassword(
                account, account.PasswordHash, model.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }

            if (result == PasswordVerificationResult.SuccessRehashNeeded)
                account.PasswordHash = _passwordHasher.HashPassword(account, model.Password);

            account.LastLoginAt = DateTime.UtcNow;
            account.LoginCount++;
            await _db.SaveChangesAsync();

            await SignInCustomerAsync(account, model.RememberMe);

            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return LocalRedirect(model.ReturnUrl);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction(nameof(Index));

            return View(new CustomerRegisterViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(CustomerRegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var normalizedEmail = NormalizeEmail(model.Email);
            if (await _db.CustomerAccounts.AnyAsync(c => c.NormalizedEmail == normalizedEmail))
            {
                ModelState.AddModelError(nameof(model.Email), "An account with this email already exists.");
                return View(model);
            }

            var account = new CustomerAccount
            {
                FullName = model.FullName.Trim(),
                Email = model.Email.Trim(),
                NormalizedEmail = normalizedEmail,
                CreatedAt = DateTime.UtcNow,
                LastLoginAt = DateTime.UtcNow,
                LoginCount = 1
            };
            account.PasswordHash = _passwordHasher.HashPassword(account, model.Password);

            _db.CustomerAccounts.Add(account);
            await _db.SaveChangesAsync();
            await SignInCustomerAsync(account, rememberMe: true);

            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return LocalRedirect(model.ReturnUrl);

            TempData["AccountMessage"] = "Your account has been created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(AuthenticationSchemes = AuthSchemes.Customer)]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idValue, out var id))
                return Challenge(AuthSchemes.Customer);

            var account = await _db.CustomerAccounts.FindAsync(id);
            if (account == null)
            {
                await HttpContext.SignOutAsync(AuthSchemes.Customer);
                return RedirectToAction(nameof(Login));
            }

            return View(account);
        }

        [Authorize(AuthenticationSchemes = AuthSchemes.Customer)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(AuthSchemes.Customer);
            return RedirectToAction("Index", "Home");
        }

        private async Task SignInCustomerAsync(CustomerAccount account, bool rememberMe)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, account.Id.ToString()),
                new(ClaimTypes.Name, account.FullName),
                new(ClaimTypes.Email, account.Email),
                new(ClaimTypes.Role, "Customer")
            };

            var identity = new ClaimsIdentity(claims, AuthSchemes.Customer);
            var properties = new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                AllowRefresh = true
            };

            if (rememberMe)
                properties.ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30);

            await HttpContext.SignInAsync(
                AuthSchemes.Customer,
                new ClaimsPrincipal(identity),
                properties);
        }

        private static string NormalizeEmail(string email) =>
            email.Trim().ToUpperInvariant();
    }
}
