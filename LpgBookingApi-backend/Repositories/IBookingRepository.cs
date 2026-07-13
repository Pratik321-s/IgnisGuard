using LpgBookingApi.Entities;

namespace LpgBookingApi.Repositories
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Task<Booking?> GetBookingWithDetailsAsync(int id);
        Task<IEnumerable<Booking>> GetCustomerBookingsAsync(int customerId);
        Task<IEnumerable<Booking>> GetDistributorBookingsAsync(int distributorId);
        Task<IEnumerable<Booking>> GetDeliveryAgentBookingsAsync(int agentId);
    }
}
