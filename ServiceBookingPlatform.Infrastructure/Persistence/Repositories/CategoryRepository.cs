using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBookingPlatform.Domain.Entities;
using ServiceBookingPlatform.Domain.Interfaces;
using ServiceBookingPlatform.Infrastructure.Persistence.Data;
using ServiceBookingPlatform.Infrastructure.Persistence.Exceptions;

namespace ServiceBookingPlatform.Infrastructure.Persistence.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context, ILogger<CategoryRepository> logger)
            : base(context, logger) { }

        public async Task<IEnumerable<Category>> GetAllWithServicesAsync()
        {
            try
            {
                return await _dbSet.Include(c => c.Services).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get categories with services");
                throw new DataAccessException($"Failed to get categories with services", ex);
            }
        }
    }
}