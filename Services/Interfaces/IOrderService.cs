using ECommerce_Web.Models.Entities;
using ECommerce_Web.Models.ViewModels;

namespace ECommerce_Web.Services.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(CheckoutViewModel checkout, CartViewModel cart);
        Task<Order?> GetByOrderNumberAsync(string orderNumber);
        Task<List<Order>> GetAllAsync();

        // Admin
        Task<Order?> GetByIdAsync(int id);
        Task UpdateStatusAsync(int id, OrderStatus status);
    }
}
