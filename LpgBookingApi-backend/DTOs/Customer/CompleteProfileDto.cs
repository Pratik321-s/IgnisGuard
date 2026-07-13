using System.ComponentModel.DataAnnotations;

namespace LpgBookingApi.DTOs.Customer
{
    public class CompleteProfileDto
    {
        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string State { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "PinCode must be exactly 6 digits.")]
        public string PinCode { get; set; } = string.Empty;

        [Required]
        public string ConnectionNumber { get; set; } = string.Empty;

        public int? PreferredDistributorId { get; set; }
    }
}
