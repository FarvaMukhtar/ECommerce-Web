using System.ComponentModel.DataAnnotations;
using ECommerce_Web.Models.Entities;

namespace ECommerce_Web.Models.ViewModels
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Please enter your full name.")]
        [Display(Name = "Full Name")]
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

        [Required(ErrorMessage = "Please enter your shipping address.")]
        [Display(Name = "Shipping Address")]
        [StringLength(250)]
        public string ShippingAddress { get; set; } = string.Empty;

        [StringLength(80)]
        public string? City { get; set; }

        [Display(Name = "Payment Method")]
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;

        // Read-only order summary shown alongside the form
        public CartViewModel Cart { get; set; } = new();
    }
}
