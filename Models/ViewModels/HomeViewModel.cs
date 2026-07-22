using ECommerce_Web.Models.Entities;

namespace ECommerce_Web.Models.ViewModels
{
    public class HomeViewModel
    {
        public IReadOnlyList<Product> FeaturedProducts { get; set; } = new List<Product>();
        public IReadOnlyList<Category> Categories { get; set; } = new List<Category>();
    }
}
