namespace ServiceBookingPlatform.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IServiceRepository Services { get; }
        IBookingRepository Bookings { get; }
        ICategoryRepository Categories { get; }
        IPaymentRepository Payments { get; }
        IReviewRepository Reviews { get; }
        IAddressRepository Addresses { get; }
        INotificationRepository Notifications { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
