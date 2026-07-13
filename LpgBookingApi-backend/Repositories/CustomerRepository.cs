using LpgBookingApi.Data;
using LpgBookingApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace LpgBookingApi.Repositories
{
    public class CustomerRepository : Repository<CustomerProfile>, ICustomerRepository
    {
        public CustomerRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<CustomerProfile?> GetProfileWithDetailsAsync(string userId)
        {
            return await _context.CustomerProfiles
                .Include(c => c.User)
                .Include(c => c.PreferredDistributor)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        
        public async Task<IEnumerable<CustomerProfile>> GetAllWithDetailsAsync()
        {
            return await _context.CustomerProfiles
                .Include(c => c.User)
                .Include(c => c.PreferredDistributor)
                .ToListAsync();
        }
    }
}
