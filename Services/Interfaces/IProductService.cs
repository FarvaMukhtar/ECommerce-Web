using ECommerce_Web.Models.Entities;

namespace ECommerce_Web.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetProductsAsync(
            IReadOnlyList<int>? categoryIds = null,
            string? search = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            bool inStock = false,
            bool outOfStock = false,
            string? sort = null);
        Task<decimal> GetHighestPriceAsync(IReadOnlyList<int>? categoryIds = null, string? search = null);
        Task<Product?> GetByIdAsync(int id);
        Task<List<Product>> GetFeaturedAsync(int count = 4);
        Task<List<Category>> GetCategoriesAsync();

        /// <summary>
        /// Returns main (top-level) categories with their subcategories loaded.
        /// </summary>
        Task<List<Category>> GetCategoryTreeAsync();

        // Admin CRUD
        Task<List<Product>> GetAllAsync();
        Task CreateAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}
