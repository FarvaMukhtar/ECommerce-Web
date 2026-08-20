using ECommerce_Web.Data;
using ECommerce_Web.Models.Entities;
using ECommerce_Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_Web.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _db;

        public ProductService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Product>> GetProductsAsync(
            IReadOnlyList<int>? categoryIds = null,
            string? search = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            bool inStock = false,
            bool outOfStock = false,
            string? sort = null)
        {
            var query = _db.Products
                .Include(p => p.Category)
                .Include(p => p.Media)
                .Include(p => p.Reviews)
                .AsQueryable();

            var selectedCategoryIds = categoryIds?
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (selectedCategoryIds is { Count: > 0 })
            {
                // Selecting a main category should also include products in its subcategories.
                var expandedIds = await ExpandCategoryIdsAsync(selectedCategoryIds);
                query = query.Where(p => expandedIds.Contains(p.CategoryId));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(p => p.Name.Contains(term) ||
                                         (p.Description != null && p.Description.Contains(term)));
            }

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            if (inStock && !outOfStock)
                query = query.Where(p => p.Stock > 0);
            else if (outOfStock && !inStock)
                query = query.Where(p => p.Stock <= 0);

            query = sort?.ToLowerInvariant() switch
            {
                "name-asc" => query.OrderBy(p => p.Name),
                "name-desc" => query.OrderByDescending(p => p.Name),
                "price-asc" => query.OrderBy(p => (double)p.Price),
                "price-desc" => query.OrderByDescending(p => (double)p.Price),
                "date-asc" => query.OrderBy(p => p.CreatedAt),
                "date-desc" => query.OrderByDescending(p => p.CreatedAt),
                _ => query.OrderByDescending(p => p.IsFeatured)
                          .ThenByDescending(p => p.CreatedAt)
            };

            return await query.ToListAsync();
        }

        public async Task<decimal> GetHighestPriceAsync(IReadOnlyList<int>? categoryIds = null, string? search = null)
        {
            var query = _db.Products.AsQueryable();

            var selectedCategoryIds = categoryIds?
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (selectedCategoryIds is { Count: > 0 })
            {
                var expandedIds = await ExpandCategoryIdsAsync(selectedCategoryIds);
                query = query.Where(p => expandedIds.Contains(p.CategoryId));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(p => p.Name.Contains(term) ||
                                         (p.Description != null && p.Description.Contains(term)));
            }

            var highestPrice = await query.Select(p => (double?)p.Price).MaxAsync() ?? 0;
            return Convert.ToDecimal(highestPrice);
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _db.Products
                .Include(p => p.Category)
                .Include(p => p.Media)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Product>> GetFeaturedAsync(int count = 4)
        {
            return await _db.Products
                .Include(p => p.Category)
                .Include(p => p.Media)
                .Include(p => p.Reviews)
                .OrderByDescending(p => p.IsFeatured)
                .ThenByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<List<Category>> GetCategoryTreeAsync()
        {
            return await _db.Categories
                .Where(c => c.ParentId == null)
                .Include(c => c.SubCategories.OrderBy(s => s.Name))
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Given selected category ids, adds the ids of any subcategories that belong
        /// to a selected main category, so filtering by a parent includes its children.
        /// </summary>
        private async Task<List<int>> ExpandCategoryIdsAsync(IReadOnlyList<int> selectedIds)
        {
            var childIds = await _db.Categories
                .Where(c => c.ParentId != null && selectedIds.Contains(c.ParentId.Value))
                .Select(c => c.Id)
                .ToListAsync();

            return selectedIds.Concat(childIds).Distinct().ToList();
        }

        // ---------- Admin CRUD ----------

        public async Task<List<Product>> GetAllAsync()
        {
            return await _db.Products
                .Include(p => p.Category)
                .Include(p => p.Media)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task CreateAsync(Product product)
        {
            product.CreatedAt = DateTime.UtcNow;
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            var existing = await _db.Products
                .Include(p => p.Media)
                .FirstOrDefaultAsync(p => p.Id == product.Id);
            if (existing == null) return;

            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.ImageUrl = product.ImageUrl;
            existing.IsFeatured = product.IsFeatured;
            existing.CategoryId = product.CategoryId;

            // Gallery add/remove is applied on the tracked entity before this call.
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return;

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
        }
    }
}
