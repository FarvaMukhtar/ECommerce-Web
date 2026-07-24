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
        // Main categories and their subcategories for the store.
        private static readonly Dictionary<string, (string Description, string[] SubCategories)> CategoryTree = new()
        {
            ["Bags"] = ("Handbags, clutches and more", new[] { "Hand Bags", "Clutches", "Shoulder Bags", "Luxury Bags" }),
            ["Jewellery"] = ("Necklaces, rings, bangles and more", new[] { "Necklaces", "Rings", "Bangles", "Earrings", "Bracelets" })
        };

        // Old demo categories that should be removed from the store.
        private static readonly string[] LegacyCategoryNames = { "Electronics", "Home & Living" };

        public static async Task SeedAsync(ApplicationDbContext context)
        {
            await context.Database.MigrateAsync();

            // Always ensure the Bags/Jewellery category tree exists (idempotent).
            await EnsureCategoryTreeAsync(context);

            // Remove legacy demo categories (and their products) if present.
            await RemoveLegacyCategoriesAsync(context);

            if (await context.Products.AnyAsync())
                return; // products already seeded

            await SeedDemoProductsAsync(context);
        }

        /// <summary>
        /// Deletes the old demo categories and any products that belong to them.
        /// Safe to run on every startup.
        /// </summary>
        private static async Task RemoveLegacyCategoriesAsync(ApplicationDbContext context)
        {
            var legacy = await context.Categories
                .Where(c => LegacyCategoryNames.Contains(c.Name))
                .ToListAsync();

            if (legacy.Count == 0)
                return;

            var legacyIds = legacy.Select(c => c.Id).ToList();

            var products = await context.Products
                .Where(p => legacyIds.Contains(p.CategoryId))
                .ToListAsync();

            if (products.Count > 0)
            {
                var productIds = products.Select(p => p.Id).ToList();

                var orderItems = await context.OrderItems
                    .Where(oi => productIds.Contains(oi.ProductId))
                    .ToListAsync();
                if (orderItems.Count > 0)
                    context.OrderItems.RemoveRange(orderItems);

                context.Products.RemoveRange(products);
            }

            context.Categories.RemoveRange(legacy);
            await context.SaveChangesAsync();
        }

        /// <summary>
        /// Creates the main categories and their subcategories if they don't already exist.
        /// Safe to run on every startup.
        /// </summary>
        private static async Task EnsureCategoryTreeAsync(ApplicationDbContext context)
        {
            var existing = await context.Categories.ToListAsync();
            var changed = false;

            foreach (var (mainName, (description, subNames)) in CategoryTree)
            {
                var main = existing.FirstOrDefault(c =>
                    c.ParentId == null &&
                    string.Equals(c.Name, mainName, StringComparison.OrdinalIgnoreCase));

                if (main == null)
                {
                    main = new Category { Name = mainName, Description = description };
                    context.Categories.Add(main);
                    await context.SaveChangesAsync();
                    existing.Add(main);
                    changed = true;
                }

                foreach (var subName in subNames)
                {
                    var subExists = existing.Any(c =>
                        c.ParentId == main.Id &&
                        string.Equals(c.Name, subName, StringComparison.OrdinalIgnoreCase));

                    if (!subExists)
                    {
                        var sub = new Category { Name = subName, ParentId = main.Id };
                        context.Categories.Add(sub);
                        existing.Add(sub);
                        changed = true;
                    }
                }
            }

            if (changed)
                await context.SaveChangesAsync();
        }

        private static async Task SeedDemoProductsAsync(ApplicationDbContext context)
        {
            var subs = await context.Categories
                .Where(c => c.ParentId != null)
                .ToDictionaryAsync(c => c.Name, c => c.Id, StringComparer.OrdinalIgnoreCase);

            int Cat(string name) => subs.TryGetValue(name, out var id) ? id : subs.Values.First();

            var products = new List<Product>
            {
                new() { Name = "Quilted Chain Hand Bag", Description = "Elegant quilted handbag with gold chain strap.", Price = 6500m, Stock = 20, CategoryId = Cat("Hand Bags"), IsFeatured = true, ImageUrl = "https://picsum.photos/seed/handbag/600/400" },
                new() { Name = "Velvet Evening Clutch", Description = "Compact velvet clutch, perfect for parties.", Price = 3200m, Stock = 35, CategoryId = Cat("Clutches"), IsFeatured = true, ImageUrl = "https://picsum.photos/seed/clutch/600/400" },
                new() { Name = "Everyday Shoulder Bag", Description = "Spacious shoulder bag for daily use.", Price = 4800m, Stock = 28, CategoryId = Cat("Shoulder Bags"), ImageUrl = "https://picsum.photos/seed/shoulderbag/600/400" },
                new() { Name = "Signature Luxury Tote", Description = "Premium leather luxury tote bag.", Price = 14500m, Stock = 12, CategoryId = Cat("Luxury Bags"), IsFeatured = true, ImageUrl = "https://picsum.photos/seed/luxurybag/600/400" },
                new() { Name = "Pearl Drop Necklace", Description = "Delicate pearl drop necklace with gold plating.", Price = 2800m, Stock = 40, CategoryId = Cat("Necklaces"), IsFeatured = true, ImageUrl = "https://picsum.photos/seed/necklace/600/400" },
                new() { Name = "Solitaire Ring", Description = "Timeless solitaire ring, cubic zirconia.", Price = 1900m, Stock = 50, CategoryId = Cat("Rings"), ImageUrl = "https://picsum.photos/seed/ring/600/400" },
                new() { Name = "Kundan Bangles Set", Description = "Set of 4 traditional kundan bangles.", Price = 3500m, Stock = 30, CategoryId = Cat("Bangles"), ImageUrl = "https://picsum.photos/seed/bangles/600/400" },
                new() { Name = "Gold Hoop Earrings", Description = "Classic gold-plated hoop earrings.", Price = 1500m, Stock = 60, CategoryId = Cat("Earrings"), ImageUrl = "https://picsum.photos/seed/earrings/600/400" },
                new() { Name = "Charm Bracelet", Description = "Dainty charm bracelet, adjustable fit.", Price = 1700m, Stock = 45, CategoryId = Cat("Bracelets"), ImageUrl = "https://picsum.photos/seed/bracelet/600/400" }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }
    }
}
