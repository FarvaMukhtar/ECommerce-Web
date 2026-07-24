using ECommerce_Web.Models.Entities;

namespace ECommerce_Web.Models.ViewModels
{
    public class ShopViewModel
    {
        public IReadOnlyList<Product> Products { get; set; } = new List<Product>();
        public IReadOnlyList<Category> Categories { get; set; } = new List<Category>();

        public List<int> SelectedCategoryIds { get; set; } = new();
        public string? SearchTerm { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public decimal HighestPrice { get; set; }
        public bool InStock { get; set; }
        public bool OutOfStock { get; set; }
        public string Sort { get; set; } = "featured";
        public string ViewMode { get; set; } = "grid";

        /// <summary>All categories flattened (main categories + their subcategories).</summary>
        public IEnumerable<Category> AllCategoriesFlat =>
            Categories.SelectMany(c => new[] { c }.Concat(c.SubCategories));

        public IEnumerable<Category> SelectedCategories =>
            AllCategoriesFlat.Where(c => SelectedCategoryIds.Contains(c.Id));

        public bool HasActiveFilters =>
            SelectedCategoryIds.Count > 0 ||
            MinPrice.HasValue ||
            MaxPrice.HasValue ||
            InStock ||
            OutOfStock ||
            !string.IsNullOrWhiteSpace(SearchTerm);
    }
}
