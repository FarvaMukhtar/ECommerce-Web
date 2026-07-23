using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_Web.Areas.Admin.Controllers
{
    /// <summary>
    /// Base for all admin pages. Forces the "Admin" area and requires an
    /// authenticated admin (via cookie authentication).
    /// </summary>
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public abstract class AdminBaseController : Controller
    {
    }
}
