using LpgBookingApi.Entities;

namespace LpgBookingApi.Repositories
{
    public interface ICustomerRepository : IRepository<CustomerProfile>
    {
        Task<CustomerProfile?> GetProfileWithDetailsAsync(string userId);
        Task<IEnumerable<CustomerProfile>> GetAllWithDetailsAsync();
    }
}
