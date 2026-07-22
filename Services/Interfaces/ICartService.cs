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
    }
}
