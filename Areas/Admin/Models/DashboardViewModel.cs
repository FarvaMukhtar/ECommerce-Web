using ECommerce_Web.Models.Entities;

namespace ECommerce_Web.Areas.Admin.Models
{
    public class DashboardViewModel
    {
        public int TotalOrders { get; set; }

        /// <summary>Money received — only Completed (COD paid on delivery).</summary>
        public decimal CompletedSales { get; set; }

        /// <summary>Confirmed + Shipped — order placed but COD not collected yet.</summary>
        public decimal UnpaidSales { get; set; }

        public int TotalProducts { get; set; }
        public int TotalCategories { get; set; }
        public int TotalCustomers { get; set; }

        public int ConfirmedOrders { get; set; }
        public int ActiveCarts { get; set; }
        public int LowStockCount { get; set; }

        public List<Order> RecentOrders { get; set; } = new();
        public List<Product> LowStockProducts { get; set; } = new();
    }
}
