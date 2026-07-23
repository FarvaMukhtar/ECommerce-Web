using ECommerce_Web.Models.Entities;

namespace ECommerce_Web.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task CreateAsync(Category category);
        Task UpdateAsync(Category category);

        /// <summary>
        /// Deletes a category. Returns false if it still has products
        /// (delete is blocked to keep data consistent).
        /// </summary>
        Task<bool> DeleteAsync(int id);
    }
}
