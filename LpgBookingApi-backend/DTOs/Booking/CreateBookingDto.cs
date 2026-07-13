using System.ComponentModel.DataAnnotations;

namespace LpgBookingApi.DTOs.Booking
{
    public class CreateBookingDto
    {
        [Required]
        [Range(1, 5, ErrorMessage = "You can book between 1 and 5 cylinders at a time.")]
        public int CylinderCount { get; set; } = 1;
    }
}
