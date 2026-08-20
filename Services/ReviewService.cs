using ECommerce_Web.Data;
using ECommerce_Web.Models.Entities;
using ECommerce_Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_Web.Services
{
    public class ReviewService : IReviewService
    {
        private readonly ApplicationDbContext _db;

        public ReviewService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<ProductReview>> GetByProductIdAsync(int productId)
        {
            return await _db.ProductReviews
                .Include(r => r.Media.OrderBy(m => m.SortOrder))
                .Where(r => r.ProductId == productId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<ProductReview>> GetAllAsync(string? search = null)
        {
            var query = _db.ProductReviews
                .Include(r => r.Product)
                .Include(r => r.Media.OrderBy(m => m.SortOrder))
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(r =>
                    r.ReviewerName.Contains(term) ||
                    r.Email.Contains(term) ||
                    r.Title.Contains(term) ||
                    r.Product!.Name.Contains(term) ||
                    (r.Comment != null && r.Comment.Contains(term)));
            }

            return await query
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<ProductReview?> GetByIdAsync(int id)
        {
            return await _db.ProductReviews
                .Include(r => r.Product)
                .Include(r => r.Media.OrderBy(m => m.SortOrder))
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<ProductReview> CreateAsync(ProductReview review)
        {
            _db.ProductReviews.Add(review);
            await _db.SaveChangesAsync();
            return review;
        }

        public async Task DeleteAsync(int id)
        {
            var review = await _db.ProductReviews
                .Include(r => r.Media)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review == null)
                return;

            _db.ProductReviews.Remove(review);
            await _db.SaveChangesAsync();
        }
    }
}
