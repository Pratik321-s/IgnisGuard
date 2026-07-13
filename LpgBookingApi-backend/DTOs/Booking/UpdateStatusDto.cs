using System.ComponentModel.DataAnnotations;

namespace LpgBookingApi.DTOs.Booking
{
    public class UpdateStatusDto
    {
        [Required]
        [RegularExpression("^(OutForDelivery|Delivered|DeliveryFailed)$", ErrorMessage = "Status must be OutForDelivery, Delivered, or DeliveryFailed.")]
        public string Status { get; set; } = string.Empty;

        public string? Otp { get; set; }
    }
}
