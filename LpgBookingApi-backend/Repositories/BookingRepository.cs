using LpgBookingApi.Data;
using LpgBookingApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace LpgBookingApi.Repositories
{
    public class BookingRepository : Repository<Booking>, IBookingRepository
    {
        public BookingRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Booking?> GetBookingWithDetailsAsync(int id)
        {
            return await _context.Bookings
                .Include(b => b.Customer)
                    .ThenInclude(c => c!.User)
                .Include(b => b.Distributor)
                    .ThenInclude(d => d!.User)
                .Include(b => b.DeliveryAgent)
                .Include(b => b.Payments)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Booking>> GetCustomerBookingsAsync(int customerId)
        {
            return await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Distributor)
                .Include(b => b.DeliveryAgent)
                .Where(b => b.CustomerId == customerId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetDistributorBookingsAsync(int distributorId)
        {
            return await _context.Bookings
                .Include(b => b.Customer)
                    .ThenInclude(c => c!.User)
                .Include(b => b.DeliveryAgent)
                .Where(b => b.DistributorId == distributorId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetDeliveryAgentBookingsAsync(int agentId)
        {
            return await _context.Bookings
                .Include(b => b.Customer)
                    .ThenInclude(c => c!.User)
                .Include(b => b.Distributor)
                .Where(b => b.DeliveryAgentId == agentId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }
    }
}
