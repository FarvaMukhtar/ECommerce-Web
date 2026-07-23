using ECommerce_Web.Models.Entities;

namespace ECommerce_Web.Areas.Admin.Models
{
    public class DashboardViewModel
    {
        public int TotalOrders { get; set; }
        public decimal TotalSales { get; set; }
        public int TotalProducts { get; set; }
        public int TotalCategories { get; set; }
        public int TotalCustomers { get; set; }

        public int PendingOrders { get; set; }
        public int ActiveCarts { get; set; }
        public int LowStockCount { get; set; }

        public List<Order> RecentOrders { get; set; } = new();
        public List<Product> LowStockProducts { get; set; } = new();
    }
}
