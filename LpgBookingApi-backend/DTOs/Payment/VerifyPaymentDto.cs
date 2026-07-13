using System.ComponentModel.DataAnnotations;

namespace LpgBookingApi.DTOs.Payment
{
    public class VerifyPaymentDto
    {
        [Required]
        public int BookingId { get; set; }

        [Required]
        public string RazorpayOrderId { get; set; } = string.Empty;

        [Required]
        public string RazorpayPaymentId { get; set; } = string.Empty;

        [Required]
        public string RazorpaySignature { get; set; } = string.Empty;
    }
}
