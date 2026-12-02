using AutoRentManager.Data.Common;
using System.ComponentModel.DataAnnotations;

namespace AutoRentManager.Data.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public Car Car { get; set; } = null!;

        [Required]
        [StringLength(ValidationConstants.ReviewCustomerNameMaxLength,
            MinimumLength = ValidationConstants.ReviewCustomerNameMinLength)]
        public string CustomerName { get; set; } = null!;
        public int Rating { get; set; }
        [Required]
        [StringLength(ValidationConstants.ReviewCommentMaxLength,
            MinimumLength = ValidationConstants.ReviewCommentMinLength)]
        public string Comment { get; set; } = null!;
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
