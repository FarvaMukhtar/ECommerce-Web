using ECommerce_Web.Models.Entities;

namespace ECommerce_Web.Services.Interfaces
{
    public interface IReviewService
    {
        Task<List<ProductReview>> GetByProductIdAsync(int productId);
        Task<List<ProductReview>> GetAllAsync(string? search = null);
        Task<ProductReview?> GetByIdAsync(int id);
        Task<ProductReview> CreateAsync(ProductReview review);
        Task DeleteAsync(int id);
    }
}
