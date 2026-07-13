using System.ComponentModel.DataAnnotations;

namespace LpgBookingApi.DTOs.Booking
{
    public class AssignAgentDto
    {
        [Required]
        public int AgentId { get; set; }
    }
}
