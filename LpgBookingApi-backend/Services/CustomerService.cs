using LpgBookingApi.DTOs.Customer;
using LpgBookingApi.Entities;
using LpgBookingApi.Repositories;
using Microsoft.AspNetCore.Identity;

namespace LpgBookingApi.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IRepository<Distributor> _distributorRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public CustomerService(
            ICustomerRepository customerRepository,
            IRepository<Distributor> distributorRepository,
            UserManager<ApplicationUser> userManager)
        {
            _customerRepository = customerRepository;
            _distributorRepository = distributorRepository;
            _userManager = userManager;
        }

        public async Task<CustomerResponseDto?> GetProfileByUserIdAsync(string userId)
        {
            var profile = await _customerRepository.GetProfileWithDetailsAsync(userId);
            if (profile == null)
            {
                return null;
            }

            return MapToResponse(profile);
        }

        public async Task<CustomerResponseDto> CompleteProfileAsync(string userId, CompleteProfileDto model)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found.");
            }

            var existingWithConnection = await _customerRepository.FindAsync(c => c.ConnectionNumber == model.ConnectionNumber && c.UserId != userId);
            if (existingWithConnection.Any())
            {
                throw new InvalidOperationException("Connection number is already registered to another user.");
            }
         
            if (model.PreferredDistributorId.HasValue)
            {
                var distributor = await _distributorRepository.GetByIdAsync(model.PreferredDistributorId.Value);
                if (distributor == null)
                {
                    throw new KeyNotFoundException("Selected preferred distributor does not exist.");
                }
            }

            var profiles = await _customerRepository.FindAsync(c => c.UserId == userId);
            var profile = profiles.FirstOrDefault();

            if (profile != null)
            {               
                throw new InvalidOperationException("Connection profile has already been set up. Please use the Edit Profile page to make changes.");
            }

            profile = new CustomerProfile
            {
                UserId = userId,
                Address = model.Address,
                City = model.City,
                State = model.State,
                PinCode = model.PinCode,
                ConnectionNumber = model.ConnectionNumber,
                PreferredDistributorId = model.PreferredDistributorId,
                Status = "Active"
            };
            await _customerRepository.AddAsync(profile);

            await _customerRepository.SaveChangesAsync();

            var savedProfile = await _customerRepository.GetProfileWithDetailsAsync(userId);
            return MapToResponse(savedProfile!);
        }

        public async Task<IEnumerable<Distributor>> GetDistributorsAsync()
        {
            return await _distributorRepository.GetAllAsync();
        }

        private CustomerResponseDto MapToResponse(CustomerProfile profile)
        {
            return new CustomerResponseDto
            {
                Id = profile.Id,
                UserId = profile.UserId,
                Email = profile.User?.Email ?? string.Empty,
                FirstName = profile.User?.FirstName ?? string.Empty,
                LastName = profile.User?.LastName ?? string.Empty,
                Address = profile.Address,
                City = profile.City,
                State = profile.State,
                PinCode = profile.PinCode,
                ConnectionNumber = profile.ConnectionNumber,
                PreferredDistributorId = profile.PreferredDistributorId,
                PreferredDistributorName = profile.PreferredDistributor?.AgencyName ?? "None",
                Status = profile.Status
            };
        }
    }
}
