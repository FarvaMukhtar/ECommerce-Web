using System.ComponentModel.DataAnnotations;

namespace ECommerce_Web.Models.Entities
{
    /// <summary>
    /// A product category (e.g. Electronics, Clothing).
    /// </summary>
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        // Navigation
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
