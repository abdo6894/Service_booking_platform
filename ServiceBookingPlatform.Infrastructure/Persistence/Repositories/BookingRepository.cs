using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBookingPlatform.Domain.Entities;
using ServiceBookingPlatform.Domain.Enums;
using ServiceBookingPlatform.Domain.Interfaces;
using ServiceBookingPlatform.Infrastructure.Persistence.Data;
using ServiceBookingPlatform.Infrastructure.Persistence.Exceptions;

namespace ServiceBookingPlatform.Infrastructure.Persistence.Repositories
{
    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        public BookingRepository(ApplicationDbContext context, ILogger<BookingRepository> logger)
            : base(context, logger) { }

        public async Task<IEnumerable<Booking>> GetByCustomerIdAsync(int customerId)
        {
            try
            {
                return await _dbSet.Where(b => b.CustomerId == customerId).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get bookings by customer: {CustomerId}", customerId);
                throw new DataAccessException($"Failed to get bookings by customer", ex);
            }
        }

        public async Task<IEnumerable<Booking>> GetByProviderIdAsync(int providerId)
        {
            try
            {
                return await _dbSet
                    .Include(b => b.Service)
                    .Where(b => b.Service.ProviderId == providerId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get bookings by provider: {ProviderId}", providerId);
                throw new DataAccessException($"Failed to get bookings by provider", ex);
            }
        }

     
        public async Task<IEnumerable<Booking>> GetByStatusAsync(BookingStatus status)
        {
            try
            {
                return await _dbSet.Where(b => b.Status == status).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get bookings by status: {Status}", status);
                throw new DataAccessException($"Failed to get bookings by status", ex);
            }
        }
    }
}