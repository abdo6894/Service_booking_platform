using ServiceBookingPlatform.Domain.Entities;

namespace ServiceBookingPlatform.Domain.Interfaces
{
    public interface IAddressRepository : IGenericRepository<Address>
    {
        Task<IEnumerable<Address>> GetUserAddressesAsync(int userId);
    }
}
