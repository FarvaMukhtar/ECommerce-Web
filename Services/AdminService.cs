using ECommerce_Web.Areas.Admin.Models;
using ECommerce_Web.Data;
using ECommerce_Web.Models.Entities;
using ECommerce_Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_Web.Services
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _db;

        public AdminService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<DashboardViewModel> GetDashboardAsync()
        {
            var orders = await _db.Orders.ToListAsync();

            var vm = new DashboardViewModel
            {
                TotalOrders = orders.Count,
                CompletedSales = orders
                    .Where(o => o.Status == OrderStatus.Completed)
                    .Sum(o => o.TotalAmount),
                UnpaidSales = orders
                    .Where(o => o.Status == OrderStatus.Confirmed || o.Status == OrderStatus.Shipped)
                    .Sum(o => o.TotalAmount),
                TotalProducts = await _db.Products.CountAsync(),
                TotalCategories = await _db.Categories.CountAsync(),
                TotalCustomers = orders.Select(o => o.Email.ToLower()).Distinct().Count(),
                ConfirmedOrders = orders.Count(o => o.Status == OrderStatus.Confirmed),
                ActiveCarts = await _db.Carts.CountAsync(c => !c.IsCheckedOut),
                LowStockCount = await _db.Products.CountAsync(p => p.Stock <= 5),
                RecentOrders = await _db.Orders
                    .OrderByDescending(o => o.CreatedAt)
                    .Take(5)
                    .ToListAsync(),
                LowStockProducts = await _db.Products
                    .Where(p => p.Stock <= 5)
                    .OrderBy(p => p.Stock)
                    .Take(5)
                    .ToListAsync()
            };

            return vm;
        }

        public async Task<List<CustomerSummary>> GetCustomersAsync(string? search = null)
        {
            var orders = await _db.Orders.ToListAsync();

            var customers = orders
                .GroupBy(o => o.Email.ToLower())
                .Select(g => new CustomerSummary
                {
                    Email = g.Key,
                    Name = g.OrderByDescending(o => o.CreatedAt).First().CustomerName,
                    Phone = g.OrderByDescending(o => o.CreatedAt).First().Phone,
                    City = g.OrderByDescending(o => o.CreatedAt).First().City,
                    OrderCount = g.Count(),
                    TotalSpent = g.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.TotalAmount),
                    LastOrderDate = g.Max(o => o.CreatedAt)
                })
                .OrderByDescending(c => c.LastOrderDate)
                .ToList();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                customers = customers
                    .Where(c => c.Name.ToLower().Contains(term) ||
                                c.Email.Contains(term) ||
                                c.Phone.Contains(term))
                    .ToList();
            }

            return customers;
        }

        public async Task<List<Order>> GetOrdersByEmailAsync(string email)
        {
            return await _db.Orders
                .Include(o => o.Items)
                .Where(o => o.Email.ToLower() == email.ToLower())
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Cart>> GetCartsAsync(bool includeCheckedOut = true)
        {
            var query = _db.Carts.Include(c => c.Lines).AsQueryable();
            if (!includeCheckedOut)
                query = query.Where(c => !c.IsCheckedOut);

            return await query
                .OrderByDescending(c => c.UpdatedAt)
                .ToListAsync();
        }

        public async Task<Cart?> GetCartByIdAsync(int id)
        {
            return await _db.Carts
                .Include(c => c.Lines)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
