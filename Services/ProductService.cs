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

        public async Task<List<Product>> GetProductsAsync(int? categoryId = null, string? search = null)
        {
            var query = _db.Products
                .Include(p => p.Category)
                .AsQueryable();

            if (categoryId.HasValue && categoryId.Value > 0)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(p => p.Name.Contains(term) ||
                                         (p.Description != null && p.Description.Contains(term)));
            }

            return await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _db.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Product>> GetFeaturedAsync(int count = 4)
        {
            return await _db.Products
                .Include(p => p.Category)
                .Where(p => p.IsFeatured)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        }

        // ---------- Admin CRUD ----------

        public async Task<List<Product>> GetAllAsync()
        {
            return await _db.Products
                .Include(p => p.Category)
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
            var existing = await _db.Products.FindAsync(product.Id);
            if (existing == null) return;

            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.ImageUrl = product.ImageUrl;
            existing.IsFeatured = product.IsFeatured;
            existing.CategoryId = product.CategoryId;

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
