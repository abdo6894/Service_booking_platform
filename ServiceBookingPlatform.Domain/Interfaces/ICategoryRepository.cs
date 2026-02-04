using ServiceBookingPlatform.Domain.Entities;

namespace ServiceBookingPlatform.Domain.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<IEnumerable<Category>> GetAllWithServicesAsync();
    }
}
