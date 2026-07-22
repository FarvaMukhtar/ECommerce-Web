using System.Text.Json;
using ECommerce_Web.Models.Cart;
using ECommerce_Web.Models.Entities;
using ECommerce_Web.Models.ViewModels;
using ECommerce_Web.Services.Interfaces;

namespace ECommerce_Web.Services
{
    /// <summary>
    /// Stores the cart in the current session as serialized JSON.
    /// </summary>
    public class CartService : ICartService
    {
        private const string CartSessionKey = "Cart";
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Session =>
            _httpContextAccessor.HttpContext?.Session
            ?? throw new InvalidOperationException("Session is not available.");

        private List<CartItem> LoadItems()
        {
            var json = Session.GetString(CartSessionKey);
            return string.IsNullOrEmpty(json)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
        }

        private void SaveItems(List<CartItem> items) =>
            Session.SetString(CartSessionKey, JsonSerializer.Serialize(items));

        public CartViewModel GetCart() => new() { Items = LoadItems() };

        public void AddToCart(Product product, int quantity = 1)
        {
            if (quantity < 1) quantity = 1;

            var items = LoadItems();
            var existing = items.FirstOrDefault(i => i.ProductId == product.Id);

            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                items.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl,
                    Quantity = quantity
                });
            }

            SaveItems(items);
        }

        public void UpdateQuantity(int productId, int quantity)
        {
            var items = LoadItems();
            var item = items.FirstOrDefault(i => i.ProductId == productId);
            if (item == null) return;

            if (quantity <= 0)
                items.Remove(item);
            else
                item.Quantity = quantity;

            SaveItems(items);
        }

        public void RemoveItem(int productId)
        {
            var items = LoadItems();
            items.RemoveAll(i => i.ProductId == productId);
            SaveItems(items);
        }

        public void Clear() => Session.Remove(CartSessionKey);

        public int GetItemCount() => LoadItems().Sum(i => i.Quantity);
    }
}
