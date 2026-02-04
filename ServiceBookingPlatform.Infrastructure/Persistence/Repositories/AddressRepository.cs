using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBookingPlatform.Domain.Entities;
using ServiceBookingPlatform.Domain.Interfaces;
using ServiceBookingPlatform.Infrastructure.Persistence.Data;
using ServiceBookingPlatform.Infrastructure.Persistence.Exceptions;

namespace ServiceBookingPlatform.Infrastructure.Persistence.Repositories
{
    public class AddressRepository : GenericRepository<Address>, IAddressRepository
    {
        public AddressRepository(ApplicationDbContext context, ILogger<AddressRepository> logger)
            : base(context, logger) { }

        public async Task<IEnumerable<Address>> GetUserAddressesAsync(int userId)
        {
            try
            {
                return await _dbSet.Where(a => a.UserId == userId).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get addresses for user: {UserId}", userId);
                throw new DataAccessException($"Failed to get addresses for user", ex);
            }
        }
    }
}

