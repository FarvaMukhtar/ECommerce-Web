using ECommerce_Web.Models.Entities;

namespace ECommerce_Web.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetProductsAsync(int? categoryId = null, string? search = null);
        Task<Product?> GetByIdAsync(int id);
        Task<List<Product>> GetFeaturedAsync(int count = 4);
        Task<List<Category>> GetCategoriesAsync();

        // Admin CRUD
        Task<List<Product>> GetAllAsync();
        Task CreateAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}
