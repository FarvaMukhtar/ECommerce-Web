using ECommerce_Web.Data;
using ECommerce_Web.Models.Entities;
using ECommerce_Web.Models.ViewModels;
using ECommerce_Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_Web.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _db;

        public OrderService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Order> CreateOrderAsync(CheckoutViewModel checkout, CartViewModel cart)
        {
            // Guard against double-submits: if the same customer already placed an
            // identical order moments ago, return it instead of creating a duplicate
            // (this also avoids reducing stock twice).
            var duplicate = await FindRecentIdenticalOrderAsync(checkout, cart);
            if (duplicate != null)
                return duplicate;

            var order = new Order
            {
                OrderNumber = GenerateOrderNumber(),
                CustomerName = checkout.CustomerName,
                Email = checkout.Email,
                Phone = checkout.Phone,
                ShippingAddress = checkout.ShippingAddress,
                City = checkout.City,
                PaymentMethod = checkout.PaymentMethod,
                TotalAmount = cart.Total,
                Status = OrderStatus.Confirmed,
                Items = cart.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    ProductName = i.Name,
                    UnitPrice = i.Price,
                    Quantity = i.Quantity
                }).ToList()
            };

            // Reduce stock for each purchased product.
            foreach (var item in order.Items)
            {
                var product = await _db.Products.FindAsync(item.ProductId);
                if (product != null)
                    product.Stock = Math.Max(0, product.Stock - item.Quantity);
            }

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            return order;
        }

        public async Task<Order?> GetByOrderNumberAsync(string orderNumber)
        {
            return await _db.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await _db.Orders
                .Include(o => o.Items)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _db.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task UpdateStatusAsync(int id, OrderStatus status)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order == null) return;

            order.Status = status;
            await _db.SaveChangesAsync();
        }

        private async Task<Order?> FindRecentIdenticalOrderAsync(CheckoutViewModel checkout, CartViewModel cart)
        {
            var cutoff = DateTime.UtcNow.AddMinutes(-2);

            var candidates = await _db.Orders
                .Include(o => o.Items)
                .Where(o => o.Email == checkout.Email
                            && o.TotalAmount == cart.Total
                            && o.CreatedAt >= cutoff)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return candidates.FirstOrDefault(o =>
                o.Items.Count == cart.Items.Count &&
                o.Items.All(oi => cart.Items.Any(ci =>
                    ci.ProductId == oi.ProductId && ci.Quantity == oi.Quantity)));
        }

        private static string GenerateOrderNumber()
        {
            var random = Guid.NewGuid().ToString("N")[..4].ToUpper();
            return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{random}";
        }
    }
}
