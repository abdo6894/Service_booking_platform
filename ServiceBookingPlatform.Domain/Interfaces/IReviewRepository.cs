using ServiceBookingPlatform.Domain.Entities;

namespace ServiceBookingPlatform.Domain.Interfaces
{
    public interface IReviewRepository : IGenericRepository<Review>
    {
        Task<IEnumerable<Review>> GetByServiceIdAsync(int serviceId);
        Task<bool> HasCustomerReviewedAsync(int customerId, int serviceId);
    }
}
