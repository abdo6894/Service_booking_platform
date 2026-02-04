using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBookingPlatform.Domain.Entities;
using ServiceBookingPlatform.Domain.Interfaces;
using ServiceBookingPlatform.Infrastructure.Persistence.Data;
using ServiceBookingPlatform.Infrastructure.Persistence.Exceptions;

namespace ServiceBookingPlatform.Infrastructure.Persistence.Repositories
{
    public class ServiceRepository : GenericRepository<Service>, IServiceRepository
    {
        public ServiceRepository(ApplicationDbContext context, ILogger<ServiceRepository> logger)
            : base(context, logger) { }

        public async Task<IEnumerable<Service>> GetByCategoryAsync(int categoryId)
        {
            try
            {
                return await _dbSet.Where(s => s.CategoryId == categoryId).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get services by category: {CategoryId}", categoryId);
                throw new DataAccessException($"Failed to get services by category", ex);
            }
        }

        public async Task<IEnumerable<Service>> GetByProviderAsync(int providerId)
        {
            try
            {
                return await _dbSet.Where(s => s.ProviderId == providerId).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get services by provider: {ProviderId}", providerId);
                throw new DataAccessException($"Failed to get services by provider", ex);
            }
        }

        public async Task<IEnumerable<Service>> GetAvailableServicesAsync()
        {
            try
            {
                return await _dbSet.Where(s => s.IsAvailable).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get available services");
                throw new DataAccessException($"Failed to get available services", ex);
            }
        }
    }
}