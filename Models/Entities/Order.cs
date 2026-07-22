using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce_Web.Models.Entities
{
    public enum OrderStatus
    {
        Pending = 0,
        Paid = 1,
        Processing = 2,
        Shipped = 3,
        Completed = 4,
        Cancelled = 5
    }

    public enum PaymentMethod
    {
        CashOnDelivery = 0,
        Card = 1
    }

    /// <summary>
    /// A customer order created at checkout.
    /// </summary>
    public class Order
    {
        public int Id { get; set; }

        /// <summary>Human-friendly order reference, e.g. ORD-20260722-AB12.</summary>
        [StringLength(30)]
        public string OrderNumber { get; set; } = string.Empty;

        // Customer / shipping details
        [Required]
        [StringLength(120)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(30)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string ShippingAddress { get; set; } = string.Empty;

        [StringLength(80)]
        public string? City { get; set; }

        // Totals
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
