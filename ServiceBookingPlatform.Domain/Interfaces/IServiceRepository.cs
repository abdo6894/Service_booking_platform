using ServiceBookingPlatform.Domain.Entities;

namespace ServiceBookingPlatform.Domain.Interfaces
{
    public interface IServiceRepository : IGenericRepository<Service>
    {
        // الأساسيات فقط
        Task<IEnumerable<Service>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<Service>> GetByProviderAsync(int providerId);
        Task<IEnumerable<Service>> GetAvailableServicesAsync();
    }
}
