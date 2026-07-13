using LpgBookingApi.DTOs.Distributor;
using LpgBookingApi.Entities;
using LpgBookingApi.Repositories;
using LpgBookingApi.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LpgBookingApi.Services
{
    public class DistributorService : IDistributorService
    {
        private readonly IRepository<Distributor> _distributorRepository;
        private readonly IRepository<DeliveryAgent> _deliveryAgentRepository;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public DistributorService(
            IRepository<Distributor> distributorRepository,
            IRepository<DeliveryAgent> deliveryAgentRepository,
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _distributorRepository = distributorRepository;
            _deliveryAgentRepository = deliveryAgentRepository;
            _roleManager = roleManager;
            _userManager = userManager;
            _context = context;
        }

        public async Task<Distributor?> GetProfileByUserIdAsync(string userId)
        {
            var list = await _distributorRepository.FindAsync(d => d.UserId == userId);
            return list.FirstOrDefault();
        }

        public async Task<Distributor> CompleteProfileAsync(string userId, CompleteDistributorProfileDto model)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found.");
            }

            var list = await _distributorRepository.FindAsync(d => d.UserId == userId);
            var distributor = list.FirstOrDefault();

            if (distributor == null)
            {
                distributor = new Distributor
                {
                    UserId = userId,
                    AgencyName = model.AgencyName,
                    Address = model.Address,
                    ContactNumber = model.ContactNumber,
                    InventoryCapacity = model.InventoryCapacity,
                    CurrentStock = model.CurrentStock
                };
                await _distributorRepository.AddAsync(distributor);
            }
            else
            {
                distributor.AgencyName = model.AgencyName;
                distributor.Address = model.Address;
                distributor.ContactNumber = model.ContactNumber;
                distributor.InventoryCapacity = model.InventoryCapacity;
                distributor.CurrentStock = model.CurrentStock;
                _distributorRepository.Update(distributor);
            }

            await _distributorRepository.SaveChangesAsync();
            return distributor;
        }

        public async Task<IEnumerable<DeliveryAgent>> GetDeliveryAgentsAsync(string distributorUserId)
        {
            var distributorList = await _distributorRepository.FindAsync(d => d.UserId == distributorUserId);
            var distributor = distributorList.FirstOrDefault();
            if (distributor == null)
            {
                throw new InvalidOperationException("Distributor profile not found.");
            }

            return await _deliveryAgentRepository.FindAsync(da => da.DistributorId == distributor.Id);
        }

        public async Task<DeliveryAgent> AddDeliveryAgentAsync(string distributorUserId, CreateDeliveryAgentDto model)
        {
            var distributorList = await _distributorRepository.FindAsync(d => d.UserId == distributorUserId);
            var distributor = distributorList.FirstOrDefault();
            if (distributor == null)
            {
                throw new InvalidOperationException("Distributor profile not found.");
            }

           
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
            {
                throw new InvalidOperationException("Email address is already in use.");
            }

            var user = new ApplicationUser
            {
                Email = model.Email,
                UserName = model.Email,
                Role = "DeliveryAgent",
                IsActive = true,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to create user account: {errors}");
            }

     
            if (!await _roleManager.RoleExistsAsync("DeliveryAgent"))
            {
                await _roleManager.CreateAsync(new IdentityRole("DeliveryAgent"));
            }
            await _userManager.AddToRoleAsync(user, "DeliveryAgent");

      
            var agent = new DeliveryAgent
            {
                UserId = user.Id,
                Name = model.Name,
                Phone = model.Phone,
                VehicleNumber = model.VehicleNumber,
                DistributorId = distributor.Id,
                IsAvailable = true
            };

            await _deliveryAgentRepository.AddAsync(agent);
            await _deliveryAgentRepository.SaveChangesAsync();

            return agent;
        }

        public async Task DeleteDeliveryAgentAsync(string distributorUserId, int agentId)
        {
            var distributorList = await _distributorRepository.FindAsync(d => d.UserId == distributorUserId);
            var distributor = distributorList.FirstOrDefault();
            if (distributor == null)
            {
                throw new InvalidOperationException("Distributor profile not found.");
            }

            var agent = await _deliveryAgentRepository.GetByIdAsync(agentId);
            if (agent == null)
            {
                throw new KeyNotFoundException("Delivery agent not found.");
            }

            if (agent.DistributorId != distributor.Id)
            {
                throw new UnauthorizedAccessException("Unauthorized attempt to access another distributor's agent.");
            }

            var hasActiveDeliveries = await _context.Bookings.AnyAsync(b => b.DeliveryAgentId == agentId &&
                (b.Status == BookingStatuses.Assigned || b.Status == BookingStatuses.OutForDelivery));
            if (hasActiveDeliveries)
            {
                throw new InvalidOperationException("Cannot delete delivery agent with active or pending deliveries. Reassign or complete those bookings first.");
            }


            var pastBookings = await _context.Bookings.Where(b => b.DeliveryAgentId == agentId).ToListAsync();
            foreach (var b in pastBookings)
            {
                b.DeliveryAgentId = null;
            }
            await _context.SaveChangesAsync();

            var user = await _userManager.FindByIdAsync(agent.UserId);
            if (user != null)
            {
                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to delete user account: {errors}");
                }
            }
            else
            {
                _deliveryAgentRepository.Delete(agent);
                await _deliveryAgentRepository.SaveChangesAsync();
            }
        }
    }
}
