using LpgBookingApi.Entities;
using LpgBookingApi.Repositories;
using LpgBookingApi.Services;
using LpgBookingApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LpgBookingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IRepository<Distributor> _distributorRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IBookingService _bookingService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(
            IRepository<Distributor> distributorRepository,
            ICustomerRepository customerRepository,
            IBookingService bookingService,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _distributorRepository = distributorRepository;
            _customerRepository = customerRepository;
            _bookingService = bookingService;
            _context = context;
            _userManager = userManager;
        }

        [HttpGet("distributors")]
        public async Task<IActionResult> GetAllDistributors()
        {
            var distributors = await _distributorRepository.GetAllAsync();
            return Ok(distributors);
        }

        [HttpGet("customers")]
        public async Task<IActionResult> GetAllCustomers()
        {
            var customers = await _customerRepository.GetAllWithDetailsAsync();
            var result = customers.Select(c => new
            {
                id = c.Id,
                connectionNumber = c.ConnectionNumber,
                userEmail = c.User != null ? c.User.Email : string.Empty,
                preferredDistributorName = c.PreferredDistributor != null ? c.PreferredDistributor.AgencyName : "Not Assigned",
                address = c.Address,
                city = c.City,
                state = c.State,
                pinCode = c.PinCode,
                status = c.Status
            });
            return Ok(result);
        }

        [HttpGet("bookings")]
        public async Task<IActionResult> GetAllBookings()
        {
            var bookings = await _bookingService.GetAllBookingsAsync();
            return Ok(bookings);
        }

        [HttpGet("agents")]
        public async Task<IActionResult> GetAllDeliveryAgents()
        {
            var agents = await _context.DeliveryAgents
                .Include(da => da.User)
                .Include(da => da.Distributor)
                .ToListAsync();

            var result = agents.Select(da => new
            {
                id = da.Id,
                name = da.Name,
                email = da.User?.Email ?? string.Empty,
                phone = da.Phone,
                vehicleNumber = da.VehicleNumber,
                distributorAgencyName = da.Distributor?.AgencyName ?? "Not Assigned",
                isAvailable = da.IsAvailable
            });

            return Ok(result);
        }

        [HttpPost("distributors/{id}/stock")]
        public async Task<IActionResult> AdjustStock(int id, [FromBody] int quantity)
        {
            var distributor = await _distributorRepository.GetByIdAsync(id);
            if (distributor == null)
            {
                return NotFound(new { message = "Distributor agency not found." });
            }

            if (quantity <= 0)
            {
                return BadRequest(new { message = "Replenishment quantity must be greater than zero." });
            }

            if (distributor.CurrentStock + quantity > distributor.InventoryCapacity)
            {
                return BadRequest(new { message = $"Replenishment of {quantity} cylinders would exceed maximum capacity. Remaining capacity is {distributor.InventoryCapacity - distributor.CurrentStock} cylinders." });
            }

            distributor.CurrentStock += quantity;
            _distributorRepository.Update(distributor);
            await _distributorRepository.SaveChangesAsync();

            return Ok(new
            {
                message = "Distributor stock replenished successfully.",
                agencyName = distributor.AgencyName,
                newStock = distributor.CurrentStock
            });
        }

        [HttpDelete("customers/{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _context.CustomerProfiles.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Customer profile not found." });
            }

            var hasActiveBookings = await _context.Bookings.AnyAsync(b => b.CustomerId == id &&
                (b.Status == BookingStatuses.Paid || b.Status == BookingStatuses.Assigned || b.Status == BookingStatuses.OutForDelivery));
            if (hasActiveBookings)
            {
                return BadRequest(new { message = "Cannot delete customer connection with active or pending bookings. Complete or cancel those bookings first." });
            }

            var bookings = await _context.Bookings.Where(b => b.CustomerId == id).ToListAsync();
            _context.Bookings.RemoveRange(bookings);

            var user = await _userManager.FindByIdAsync(customer.UserId);
            if (user != null)
            {
                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return BadRequest(new { message = $"Failed to delete user account: {errors}" });
                }
            }
            else
            {
                _context.CustomerProfiles.Remove(customer);
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Customer connection and history deleted successfully." });
        }

        [HttpDelete("distributors/{id}")]
        public async Task<IActionResult> DeleteDistributor(int id)
        {
            var distributor = await _context.Distributors.FindAsync(id);
            if (distributor == null)
            {
                return NotFound(new { message = "Distributor profile not found." });
            }

 
            var hasActiveBookings = await _context.Bookings.AnyAsync(b => b.DistributorId == id &&
                (b.Status == BookingStatuses.Paid || b.Status == BookingStatuses.Assigned || b.Status == BookingStatuses.OutForDelivery));
            if (hasActiveBookings)
            {
                return BadRequest(new { message = "Cannot delete distributor agency with active or pending bookings. Complete or cancel those bookings first." });
            }

            var bookings = await _context.Bookings.Where(b => b.DistributorId == id).ToListAsync();
            _context.Bookings.RemoveRange(bookings);

           
            var agents = await _context.DeliveryAgents.Where(da => da.DistributorId == id).ToListAsync();
            foreach (var agent in agents)
            {
                var agentUser = await _userManager.FindByIdAsync(agent.UserId);
                if (agentUser != null)
                {
                    await _userManager.DeleteAsync(agentUser);
                }
                else
                {
                    _context.DeliveryAgents.Remove(agent);
                }
            }

           
            var user = await _userManager.FindByIdAsync(distributor.UserId);
            if (user != null)
            {
                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return BadRequest(new { message = $"Failed to delete distributor user account: {errors}" });
                }
            }
            else
            {
                _context.Distributors.Remove(distributor);
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Distributor agency, drivers, and history deleted successfully." });
        }
    }
}
