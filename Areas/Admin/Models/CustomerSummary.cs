namespace ECommerce_Web.Areas.Admin.Models
{
    /// <summary>
    /// A customer built up from their orders (there is no user-account table).
    /// </summary>
    public class CustomerSummary
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? City { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalSpent { get; set; }
        public DateTime LastOrderDate { get; set; }
    }
}
