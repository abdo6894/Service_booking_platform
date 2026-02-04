using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBookingPlatform.Domain.Entities;
using ServiceBookingPlatform.Domain.Enums;
using ServiceBookingPlatform.Domain.Interfaces;
using ServiceBookingPlatform.Infrastructure.Persistence.Data;
using ServiceBookingPlatform.Infrastructure.Persistence.Exceptions;

namespace ServiceBookingPlatform.Infrastructure.Persistence.Repositories
{
    public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
    {
        public PaymentRepository(ApplicationDbContext context, ILogger<PaymentRepository> logger)
            : base(context, logger) { }

        public async Task<Payment?> GetByBookingIdAsync(int bookingId)
        {
            try
            {
                return await _dbSet.FirstOrDefaultAsync(p => p.BookingId == bookingId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get payment by booking: {BookingId}", bookingId);
                throw new DataAccessException($"Failed to get payment by booking", ex);
            }
        }
        public async Task<bool> UpdateStatusAsync(int paymentId, PaymentStatus status)
        {
            try
            {
                var payment = await GetByIdAsync(paymentId);
                if (payment == null) return false;

                payment.Status = status;
                await UpdateAsync(payment);
                return true;
            }
            catch (DataAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update payment status: {PaymentId}", paymentId);
                throw new DataAccessException($"Failed to update payment status", ex);
            }
        }
    }
}