using ServiceBookingPlatform.Domain.Entities;

namespace ServiceBookingPlatform.Domain.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByPhoneAsync(string phone);
        Task<IEnumerable<User>> GetServiceProvidersAsync(int? categoryId = null);

    }
}
