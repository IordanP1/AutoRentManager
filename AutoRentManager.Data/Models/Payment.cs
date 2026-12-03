using AutoRentManager.Data.Common;
using System.ComponentModel.DataAnnotations;

namespace AutoRentManager.Data.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public Reservation? Reservation { get; set; }

        [Required]
        [StringLength(ValidationConstants.PaymentMethodMaxLength,
            MinimumLength = ValidationConstants.PaymentMethodMinLength)]
        public string PaymentMethod { get; set; } = null!;

        [Range(typeof(decimal), ValidationConstants.PaymentAmountMinValue, 
            ValidationConstants.PaymentAmountMaxValue)]
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }

        [Required]
        [StringLength(ValidationConstants.PaymentStatusMaxLength,
            MinimumLength = ValidationConstants.PaymentStatusMinLength)]
        public string Status { get; set; } = null!;
    }
}
