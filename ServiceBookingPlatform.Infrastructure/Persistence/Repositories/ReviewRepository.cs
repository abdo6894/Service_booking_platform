using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBookingPlatform.Domain.Entities;
using ServiceBookingPlatform.Domain.Interfaces;
using ServiceBookingPlatform.Infrastructure.Persistence.Data;
using ServiceBookingPlatform.Infrastructure.Persistence.Exceptions;

namespace ServiceBookingPlatform.Infrastructure.Persistence.Repositories
{
    public class ReviewRepository : GenericRepository<Review>, IReviewRepository
    {
        public ReviewRepository(ApplicationDbContext context, ILogger<ReviewRepository> logger)
            : base(context, logger) { }

        public async Task<IEnumerable<Review>> GetByServiceIdAsync(int serviceId)
        {
            try
            {
                return await _dbSet.Where(r => r.ServiceId == serviceId).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get reviews by service: {ServiceId}", serviceId);
                throw new DataAccessException($"Failed to get reviews by service", ex);
            }
        }

        public async Task<bool> HasCustomerReviewedAsync(int customerId, int serviceId)
        {
            try
            {
                return await _dbSet.AnyAsync(r => r.CustomerId == customerId && r.ServiceId == serviceId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to check if customer reviewed: Customer={CustomerId}, Service={ServiceId}",
                    customerId, serviceId);
                throw new DataAccessException($"Failed to check if customer reviewed", ex);
            }
        }
    }
}
