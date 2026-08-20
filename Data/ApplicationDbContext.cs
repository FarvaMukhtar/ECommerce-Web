using ECommerce_Web.Data;
using ECommerce_Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartLine> CartLines => Set<CartLine>();
        public DbSet<ProductMedia> ProductMedia => Set<ProductMedia>();
        public DbSet<CustomerAccount> CustomerAccounts => Set<CustomerAccount>();
        public DbSet<ProductReview> ProductReviews => Set<ProductReview>();
        public DbSet<ProductReviewMedia> ProductReviewMedia => Set<ProductReviewMedia>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Self-referencing category hierarchy (main category -> subcategories).
            modelBuilder.Entity<Category>()
                .HasOne(c => c.Parent)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(c => c.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            modelBuilder.Entity<CartLine>()
                .HasOne(cl => cl.Cart)
                .WithMany(c => c.Lines)
                .HasForeignKey(cl => cl.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Cart>()
                .HasIndex(c => c.SessionId);

            modelBuilder.Entity<ProductMedia>()
                .HasOne(m => m.Product)
                .WithMany(p => p.Media)
                .HasForeignKey(m => m.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CustomerAccount>()
                .HasIndex(c => c.NormalizedEmail)
                .IsUnique();

            modelBuilder.Entity<ProductReview>()
                .HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductReview>()
                .HasOne(r => r.CustomerAccount)
                .WithMany(c => c.Reviews)
                .HasForeignKey(r => r.CustomerAccountId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ProductReviewMedia>()
                .HasOne(m => m.ProductReview)
                .WithMany(r => r.Media)
                .HasForeignKey(m => m.ProductReviewId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
