using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce_Web.Models.Entities
{
    /// <summary>
    /// A guest or customer review for a product. Login is not required.
    /// Email is stored for admin use only and is never shown publicly.
    /// </summary>
    public class ProductReview
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        /// <summary>Optional link if the reviewer was logged in.</summary>
        public int? CustomerAccountId { get; set; }
        public CustomerAccount? CustomerAccount { get; set; }

        [Required]
        [StringLength(100)]
        public string ReviewerName { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(200)]
        public string Email { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; }

        [StringLength(2000)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ProductReviewMedia> Media { get; set; } = new List<ProductReviewMedia>();

        [NotMapped]
        public string DisplayName =>
            string.IsNullOrWhiteSpace(ReviewerName) ? "Anonymous" : ReviewerName;
    }
}
