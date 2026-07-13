using LpgBookingApi.DTOs.Booking;
using LpgBookingApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LpgBookingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "DeliveryAgent")]
    public class DeliveryAgentController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public DeliveryAgentController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var agent = await _bookingService.GetDeliveryAgentByUserIdAsync(userId);
            if (agent == null)
            {
                return NotFound(new { message = "Delivery agent details not found." });
            }

            return Ok(new
            {
                id = agent.Id,
                name = agent.Name,
                phone = agent.Phone,
                vehicleNumber = agent.VehicleNumber,
                isAvailable = agent.IsAvailable
            });
        }

        [HttpGet("deliveries")]
        public async Task<IActionResult> GetDeliveries()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var deliveries = await _bookingService.GetDeliveryAgentBookingsAsync(userId);
            return Ok(deliveries);
        }

        [HttpPost("deliveries/{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            try
            {
                var updatedBooking = await _bookingService.UpdateDeliveryStatusAsync(id, model.Status, userId, model.Otp);
                return Ok(new
                {
                    message = $"Delivery status updated to {model.Status} successfully.",
                    booking = updatedBooking
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
