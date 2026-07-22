using ECommerce_Web.Models.Cart;

namespace ECommerce_Web.Models.ViewModels
{
    public class CartViewModel
    {
        public List<CartItem> Items { get; set; } = new();

        public decimal Subtotal => Items.Sum(i => i.LineTotal);
        public decimal ShippingFee => Items.Any() ? 200m : 0m;
        public decimal Total => Subtotal + ShippingFee;
        public int TotalQuantity => Items.Sum(i => i.Quantity);
    }
}
