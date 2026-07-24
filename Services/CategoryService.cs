using ECommerce_Web.Data;
using ECommerce_Web.Models.Entities;
using ECommerce_Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_Web.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _db;

        public CategoryService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _db.Categories
                .Include(c => c.Products)
                .Include(c => c.Parent)
                .Include(c => c.SubCategories)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task CreateAsync(Category category)
        {
            _db.Categories.Add(category);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            var existing = await _db.Categories.FindAsync(category.Id);
            if (existing == null) return;

            existing.Name = category.Name;
            existing.Description = category.Description;
            // A category cannot be its own parent.
            existing.ParentId = category.ParentId == category.Id ? null : category.ParentId;

            await _db.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _db.Categories
                .Include(c => c.Products)
                .Include(c => c.SubCategories)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null) return true;
            if (category.Products.Any()) return false; // has products -> block delete
            if (category.SubCategories.Any()) return false; // has subcategories -> block delete

            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
