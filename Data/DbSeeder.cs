using ECommerce_Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_Web.Data
{
    /// <summary>
    /// Applies pending migrations and seeds initial demo data
    /// (categories + products) the first time the app runs.
    /// </summary>
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            await context.Database.MigrateAsync();

            if (await context.Products.AnyAsync())
                return; // already seeded

            var electronics = new Category { Name = "Electronics", Description = "Gadgets and devices" };
            var fashion = new Category { Name = "Fashion", Description = "Clothing and accessories" };
            var home = new Category { Name = "Home & Living", Description = "Home essentials" };

            await context.Categories.AddRangeAsync(electronics, fashion, home);
            await context.SaveChangesAsync();

            var products = new List<Product>
            {
                new() { Name = "Wireless Headphones", Description = "Noise-cancelling over-ear headphones with 30h battery.", Price = 8500m, Stock = 25, CategoryId = electronics.Id, IsFeatured = true, ImageUrl = "https://picsum.photos/seed/headphones/600/400" },
                new() { Name = "Smart Watch", Description = "Fitness tracking, notifications and heart-rate monitor.", Price = 12000m, Stock = 18, CategoryId = electronics.Id, IsFeatured = true, ImageUrl = "https://picsum.photos/seed/smartwatch/600/400" },
                new() { Name = "Bluetooth Speaker", Description = "Portable waterproof speaker with deep bass.", Price = 4500m, Stock = 40, CategoryId = electronics.Id, ImageUrl = "https://picsum.photos/seed/speaker/600/400" },
                new() { Name = "Cotton T-Shirt", Description = "Soft premium cotton, unisex fit.", Price = 1500m, Stock = 100, CategoryId = fashion.Id, IsFeatured = true, ImageUrl = "https://picsum.photos/seed/tshirt/600/400" },
                new() { Name = "Denim Jacket", Description = "Classic blue denim jacket for all seasons.", Price = 5500m, Stock = 30, CategoryId = fashion.Id, ImageUrl = "https://picsum.photos/seed/jacket/600/400" },
                new() { Name = "Leather Wallet", Description = "Genuine leather bi-fold wallet.", Price = 2500m, Stock = 60, CategoryId = fashion.Id, ImageUrl = "https://picsum.photos/seed/wallet/600/400" },
                new() { Name = "Ceramic Mug Set", Description = "Set of 4 stylish ceramic mugs.", Price = 2000m, Stock = 50, CategoryId = home.Id, ImageUrl = "https://picsum.photos/seed/mug/600/400" },
                new() { Name = "Table Lamp", Description = "Modern LED desk lamp with adjustable brightness.", Price = 3200m, Stock = 22, CategoryId = home.Id, IsFeatured = true, ImageUrl = "https://picsum.photos/seed/lamp/600/400" },
                new() { Name = "Throw Pillow", Description = "Soft decorative pillow, 45x45cm.", Price = 1200m, Stock = 80, CategoryId = home.Id, ImageUrl = "https://picsum.photos/seed/pillow/600/400" }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }
    }
}
