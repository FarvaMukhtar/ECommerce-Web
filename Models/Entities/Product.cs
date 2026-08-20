using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce_Web.Models.Entities
{
    /// <summary>
    /// A product that can be listed in the shop and added to the cart.
    /// </summary>
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        [Range(0, 1_000_000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        /// <summary>Available stock quantity.</summary>
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        /// <summary>Relative path or URL of the product image.</summary>
        [StringLength(300)]
        public string? ImageUrl { get; set; }

        public bool IsFeatured { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign key + navigation
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        /// <summary>Images and videos displayed in the product gallery.</summary>
        public ICollection<ProductMedia> Media { get; set; } = new List<ProductMedia>();

        /// <summary>Customer reviews for this product.</summary>
        public ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();

        [NotMapped]
        public int ReviewCount => Reviews?.Count ?? 0;

        [NotMapped]
        public double AverageRating =>
            Reviews == null || Reviews.Count == 0 ? 0 : Reviews.Average(r => r.Rating);
    }
}
