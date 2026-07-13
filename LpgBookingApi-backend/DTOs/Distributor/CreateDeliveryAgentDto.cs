using System.ComponentModel.DataAnnotations;

namespace LpgBookingApi.DTOs.Distributor
{
    public class CreateDeliveryAgentDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string VehicleNumber { get; set; } = string.Empty;
    }
}
