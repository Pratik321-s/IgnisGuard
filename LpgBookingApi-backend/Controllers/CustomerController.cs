using LpgBookingApi.DTOs.Customer;
using LpgBookingApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LpgBookingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Customer")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var profile = await _customerService.GetProfileByUserIdAsync(userId);
            if (profile == null)
            {
                return NotFound(new { message = "Profile not completed yet." });
            }

            return Ok(profile);
        }

        [HttpPost("profile")]
        public async Task<IActionResult> CompleteProfile([FromBody] CompleteProfileDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            try
            {
                var profile = await _customerService.CompleteProfileAsync(userId, model);
                return Ok(profile);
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

        [HttpGet("distributors")]
        public async Task<IActionResult> GetDistributors()
        {
            var distributors = await _customerService.GetDistributorsAsync();
            var response = distributors.Select(d => new
            {
                d.Id,
                d.AgencyName,
                d.Address,
                d.ContactNumber,
                d.CurrentStock
            });
            return Ok(response);
        }
    }
}
