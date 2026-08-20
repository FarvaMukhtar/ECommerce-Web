using System.ComponentModel.DataAnnotations;

namespace ECommerce_Web.Models.ViewModels
{
    public class ProductReviewFormViewModel
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Please enter your name (or Anonymous).")]
        [StringLength(100)]
        [Display(Name = "Your name")]
        public string ReviewerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a review title.")]
        [StringLength(150)]
        [Display(Name = "Review title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please write your review.")]
        [StringLength(2000, ErrorMessage = "Review text cannot exceed 2000 characters.")]
        [Display(Name = "Your review")]
        public string Comment { get; set; } = string.Empty;

        [Required]
        [Range(1, 5, ErrorMessage = "Please select a rating from 1 to 5.")]
        [Display(Name = "Rating")]
        public int Rating { get; set; } = 5;

        [Required(ErrorMessage = "Please enter your email.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(200)]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Photos")]
        public List<IFormFile>? MediaFiles { get; set; }
    }
}
