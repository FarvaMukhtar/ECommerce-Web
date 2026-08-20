using System.ComponentModel.DataAnnotations;

namespace ECommerce_Web.Models.Entities
{
    /// <summary>
    /// An image or video uploaded by a customer as part of a product review.
    /// </summary>
    public class ProductReviewMedia
    {
        public int Id { get; set; }

        public int ProductReviewId { get; set; }
        public ProductReview? ProductReview { get; set; }

        [Required]
        [StringLength(300)]
        public string MediaUrl { get; set; } = string.Empty;

        public ProductMediaType MediaType { get; set; }

        [StringLength(255)]
        public string? OriginalFileName { get; set; }

        public int SortOrder { get; set; }
    }
}
