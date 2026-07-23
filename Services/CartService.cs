using System.Text.Json;
using ECommerce_Web.Data;
using ECommerce_Web.Models.Cart;
using ECommerce_Web.Models.Entities;
using ECommerce_Web.Models.ViewModels;
using ECommerce_Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_Web.Services
{
    /// <summary>
    /// Stores the live cart in the current session as serialized JSON, and also
    /// mirrors it into the database so the admin panel can track who is shopping.
    /// </summary>
    public class CartService : ICartService
    {
        private const string CartSessionKey = "Cart";
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationDbContext _db;

        public CartService(IHttpContextAccessor httpContextAccessor, ApplicationDbContext db)
        {
            _httpContextAccessor = httpContextAccessor;
            _db = db;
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

        private void SaveItems(List<CartItem> items)
        {
            Session.SetString(CartSessionKey, JsonSerializer.Serialize(items));
            SyncToDb(items);
        }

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

        public void Clear()
        {
            Session.Remove(CartSessionKey);

            // Remove only the still-active (not checked out) DB cart for this session.
            var sessionId = Session.Id;
            var cart = _db.Carts.FirstOrDefault(c => c.SessionId == sessionId && !c.IsCheckedOut);
            if (cart != null)
            {
                _db.Carts.Remove(cart);
                _db.SaveChanges();
            }
        }

        public int GetItemCount() => LoadItems().Sum(i => i.Quantity);

        public void MarkCheckedOut(string customerName)
        {
            var sessionId = Session.Id;
            var cart = _db.Carts.FirstOrDefault(c => c.SessionId == sessionId && !c.IsCheckedOut);
            if (cart == null) return;

            cart.IsCheckedOut = true;
            cart.CustomerName = customerName;
            cart.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();
        }

        /// <summary>
        /// Keeps a database copy of the session cart up to date so admins can
        /// see active / abandoned carts.
        /// </summary>
        private void SyncToDb(List<CartItem> items)
        {
            var sessionId = Session.Id;
            if (string.IsNullOrEmpty(sessionId)) return;

            var cart = _db.Carts
                .Include(c => c.Lines)
                .FirstOrDefault(c => c.SessionId == sessionId && !c.IsCheckedOut);

            // Empty cart -> remove the DB record entirely.
            if (items.Count == 0)
            {
                if (cart != null)
                {
                    _db.Carts.Remove(cart);
                    _db.SaveChanges();
                }
                return;
            }

            if (cart == null)
            {
                cart = new Models.Entities.Cart { SessionId = sessionId };
                _db.Carts.Add(cart);
            }
            else
            {
                _db.CartLines.RemoveRange(cart.Lines);
            }

            cart.UpdatedAt = DateTime.UtcNow;
            cart.Lines = items.Select(i => new CartLine
            {
                ProductId = i.ProductId,
                ProductName = i.Name,
                UnitPrice = i.Price,
                Quantity = i.Quantity
            }).ToList();

            _db.SaveChanges();
        }
    }
}
