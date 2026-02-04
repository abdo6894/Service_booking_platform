using ServiceBookingPlatform.Domain.Entities;
using ServiceBookingPlatform.Domain.Enums;

namespace ServiceBookingPlatform.Domain.Interfaces
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<Payment?> GetByBookingIdAsync(int bookingId);


        Task<bool> UpdateStatusAsync(int paymentId, PaymentStatus status);
    }
}