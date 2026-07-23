using ECommerce_Web.Models.Entities;
using ECommerce_Web.Models.ViewModels;

namespace ECommerce_Web.Services.Interfaces
{
    /// <summary>
    /// Session-based shopping cart (no login required).
    /// </summary>
    public interface ICartService
    {
        CartViewModel GetCart();
        void AddToCart(Product product, int quantity = 1);
        void UpdateQuantity(int productId, int quantity);
        void RemoveItem(int productId);
        void Clear();
        int GetItemCount();

        /// <summary>
        /// Marks the current session's persisted cart as checked out and records
        /// the customer name, so the admin panel can see it converted into an order.
        /// </summary>
        void MarkCheckedOut(string customerName);
    }
}
