using LpgBookingApi.DTOs.Customer;
using LpgBookingApi.Entities;

namespace LpgBookingApi.Services
{
    public interface ICustomerService
    {
        Task<CustomerResponseDto?> GetProfileByUserIdAsync(string userId);
        Task<CustomerResponseDto> CompleteProfileAsync(string userId, CompleteProfileDto model);
        Task<IEnumerable<Distributor>> GetDistributorsAsync();
    }
}
