namespace ECommerce_Web.Models.Cart
{
    /// <summary>
    /// A cart line stored in the user's session (serialized as JSON).
    /// </summary>
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public int Quantity { get; set; }

        public decimal LineTotal => Price * Quantity;
    }
}
