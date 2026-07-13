using LpgBookingApi.DTOs.Booking;
using LpgBookingApi.DTOs.Distributor;
using LpgBookingApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LpgBookingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Distributor")]
    public class DistributorController : ControllerBase
    {
        private readonly IDistributorService _distributorService;
        private readonly IBookingService _bookingService;

        public DistributorController(IDistributorService distributorService, IBookingService bookingService)
        {
            _distributorService = distributorService;
            _bookingService = bookingService;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var profile = await _distributorService.GetProfileByUserIdAsync(userId);
            if (profile == null)
            {
                return NotFound(new { message = "Distributor profile not found." });
            }

            return Ok(profile);
        }

        [HttpPost("profile")]
        public async Task<IActionResult> CompleteProfile([FromBody] CompleteDistributorProfileDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            try
            {
                var profile = await _distributorService.CompleteProfileAsync(userId, model);
                return Ok(profile);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("bookings")]
        public async Task<IActionResult> GetBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var bookings = await _bookingService.GetDistributorBookingsAsync(userId);
            return Ok(bookings);
        }

        [HttpPost("bookings/{id}/assign")]
        public async Task<IActionResult> AssignAgent(int id, [FromBody] AssignAgentDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            try
            {
                var updatedBooking = await _bookingService.AssignDeliveryAgentAsync(id, model.AgentId, userId);
                return Ok(new
                {
                    message = "Delivery agent assigned and stock allocated successfully.",
                    booking = updatedBooking
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("agents")]
        public async Task<IActionResult> GetAgents()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var agents = await _distributorService.GetDeliveryAgentsAsync(userId);
            var response = agents.Select(da => new
            {
                da.Id,
                da.Name,
                da.Phone,
                da.VehicleNumber,
                da.IsAvailable
            });
            return Ok(response);
        }

        [HttpPost("agents")]
        public async Task<IActionResult> AddAgent([FromBody] CreateDeliveryAgentDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            try
            {
                var agent = await _distributorService.AddDeliveryAgentAsync(userId, model);
                return Ok(new
                {
                    message = "Delivery agent registered successfully.",
                    agent = new
                    {
                        agent.Id,
                        agent.Name,
                        agent.Phone,
                        agent.VehicleNumber,
                        agent.IsAvailable
                    }
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("agents/{id}")]
        public async Task<IActionResult> DeleteAgent(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            try
            {
                await _distributorService.DeleteDeliveryAgentAsync(userId, id);
                return Ok(new { message = "Delivery agent deleted successfully." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
