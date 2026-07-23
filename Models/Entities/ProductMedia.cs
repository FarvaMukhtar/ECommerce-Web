using System.ComponentModel.DataAnnotations;

namespace ECommerce_Web.Models.Entities
{
    public enum ProductMediaType
    {
        Image = 0,
        Video = 1
    }

    /// <summary>
    /// An image or video belonging to a product gallery.
    /// </summary>
    public class ProductMedia
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Required]
        [StringLength(300)]
        public string MediaUrl { get; set; } = string.Empty;

        public ProductMediaType MediaType { get; set; }

        [StringLength(255)]
        public string? OriginalFileName { get; set; }

        public int SortOrder { get; set; }
    }
}
