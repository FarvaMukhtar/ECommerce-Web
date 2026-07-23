using ECommerce_Web.Areas.Admin.Models;
using ECommerce_Web.Models.Entities;

namespace ECommerce_Web.Services.Interfaces
{
    /// <summary>
    /// Read-only aggregations used by the admin panel:
    /// dashboard stats, customer list (from orders) and cart tracking.
    /// </summary>
    public interface IAdminService
    {
        Task<DashboardViewModel> GetDashboardAsync();

        Task<List<CustomerSummary>> GetCustomersAsync(string? search = null);
        Task<List<Order>> GetOrdersByEmailAsync(string email);

        Task<List<Cart>> GetCartsAsync(bool includeCheckedOut = true);
        Task<Cart?> GetCartByIdAsync(int id);
    }
}
