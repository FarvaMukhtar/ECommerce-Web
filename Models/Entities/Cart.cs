using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce_Web.Models.Entities
{
    /// <summary>
    /// A persistent copy of a shopping cart, saved to the database so the
    /// admin panel can see who is shopping (active carts) and which carts
    /// were abandoned or converted into an order.
    /// The live cart still lives in the user's session; this is a mirror.
    /// </summary>
    public class Cart
    {
        public int Id { get; set; }

        /// <summary>The browser session that owns this cart.</summary>
        [Required]
        [StringLength(100)]
        public string SessionId { get; set; } = string.Empty;

        /// <summary>Filled in at checkout time (before that the shopper is anonymous).</summary>
        [StringLength(120)]
        public string? CustomerName { get; set; }

        /// <summary>True once this cart has been turned into an order.</summary>
        public bool IsCheckedOut { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<CartLine> Lines { get; set; } = new List<CartLine>();

        [NotMapped]
        public int ItemCount => Lines.Sum(l => l.Quantity);

        [NotMapped]
        public decimal Total => Lines.Sum(l => l.LineTotal);
    }
}
