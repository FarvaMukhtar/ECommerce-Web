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

        /// <summary>
        /// Optional parent category. Top-level (main) categories have no parent;
        /// subcategories point to their main category.
        /// </summary>
        public int? ParentId { get; set; }
        public Category? Parent { get; set; }

        /// <summary>Child subcategories that belong under this category.</summary>
        public ICollection<Category> SubCategories { get; set; } = new List<Category>();

        /// <summary>True when this is a main (top-level) category.</summary>
        public bool IsMainCategory => ParentId == null;

        // Navigation
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
