using ECommerce_Web.Models.Entities;

namespace ECommerce_Web.Models.ViewModels
{
    public class ProductDetailsViewModel
    {
        public Product Product { get; set; } = null!;

        public List<ProductReview> Reviews { get; set; } = new();

        public ProductReviewFormViewModel ReviewForm { get; set; } = new();

        public double AverageRating { get; set; }
    }
}
