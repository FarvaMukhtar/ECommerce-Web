using ECommerce_Web.Models.Entities;

namespace ECommerce_Web.Models.ViewModels
{
    public class ShopViewModel
    {
        public IReadOnlyList<Product> Products { get; set; } = new List<Product>();
        public IReadOnlyList<Category> Categories { get; set; } = new List<Category>();

        public int? SelectedCategoryId { get; set; }
        public string? SearchTerm { get; set; }
    }
}
