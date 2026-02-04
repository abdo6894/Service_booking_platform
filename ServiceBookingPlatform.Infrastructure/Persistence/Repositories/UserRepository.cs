using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBookingPlatform.Domain.Entities;
using ServiceBookingPlatform.Domain.Enums;
using ServiceBookingPlatform.Domain.Interfaces;
using ServiceBookingPlatform.Infrastructure.Persistence.Data;
using ServiceBookingPlatform.Infrastructure.Persistence.Exceptions;

namespace ServiceBookingPlatform.Infrastructure.Persistence.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context, ILogger<UserRepository> logger)
            : base(context, logger) { }

        public async Task<User?> GetByEmailAsync(string email)
        {
            try
            {
                return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get user by email: {Email}", email);
                throw new DataAccessException($"Failed to get user by email", ex);
            }
        }

        public async Task<User?> GetByPhoneAsync(string phone)
        {
            try
            {
                return await _dbSet.FirstOrDefaultAsync(u => u.PhoneNumber == phone);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get user by phone: {Phone}", phone);
                throw new DataAccessException($"Failed to get user by phone", ex);
            }
        }
        public async Task<IEnumerable<User>> GetServiceProvidersAsync(int? categoryId = null)
        {
            try
            {
                var query = _dbSet.Where(u => u.Role == UserRole.ServiceProvider);

                if (categoryId.HasValue)
                {
                    query = query.Include(u => u.Services)
                                 .Where(u => u.Services.Any(s => s.CategoryId == categoryId.Value));
                }

                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get service providers. CategoryId: {CategoryId}", categoryId);
                throw new DataAccessException($"Failed to get service providers", ex);
            }
        }
    }
}