using System.ComponentModel.DataAnnotations;

namespace ECommerce_Web.Models.Entities
{
    public class CustomerAccount
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string NormalizedEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string PasswordHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LastLoginAt { get; set; }

        public int LoginCount { get; set; }

        public ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
    }
}
