using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using ServiceBookingPlatform.Domain.Interfaces;
using ServiceBookingPlatform.Infrastructure.Persistence.Data;
using ServiceBookingPlatform.Infrastructure.Persistence.Exceptions;
using ServiceBookingPlatform.Infrastructure.Persistence.Repositories;

namespace ServiceBookingPlatform.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private readonly ILoggerFactory _loggerFactory;
        private readonly ILogger<UnitOfWork> _logger;
        private IDbContextTransaction _transaction;

        // Repositories
        private IUserRepository _users;
        private IServiceRepository _services;
        private IBookingRepository _bookings;
        private ICategoryRepository _categories;
        private IPaymentRepository _payments;
        private IReviewRepository _reviews;
        private IAddressRepository _addresses;
        private INotificationRepository _notifications;

        public UnitOfWork(
            ApplicationDbContext context,
            ILoggerFactory loggerFactory)
        {
            _context = context;
            _loggerFactory = loggerFactory;
            _logger = _loggerFactory.CreateLogger<UnitOfWork>();
        }

        // Properties
        public IUserRepository Users => _users ??= new UserRepository(_context, _loggerFactory.CreateLogger<UserRepository>());
        public IServiceRepository Services => _services ??= new ServiceRepository(_context, _loggerFactory.CreateLogger<ServiceRepository>());
        public IBookingRepository Bookings => _bookings ??= new BookingRepository(_context, _loggerFactory.CreateLogger<BookingRepository>());
        public ICategoryRepository Categories => _categories ??= new CategoryRepository(_context, _loggerFactory.CreateLogger<CategoryRepository>());
        public IPaymentRepository Payments => _payments ??= new PaymentRepository(_context, _loggerFactory.CreateLogger<PaymentRepository>());
        public IReviewRepository Reviews => _reviews ??= new ReviewRepository(_context, _loggerFactory.CreateLogger<ReviewRepository>());
        public IAddressRepository Addresses => _addresses ??= new AddressRepository(_context, _loggerFactory.CreateLogger<AddressRepository>());
        public INotificationRepository Notifications => _notifications ??= new NotificationRepository(_context, _loggerFactory.CreateLogger<NotificationRepository>());

        public async Task<int> SaveChangesAsync()
        {
            try
            {
                return await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save changes in UnitOfWork");
                throw new DataAccessException("Failed to save changes", ex);
            }
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            try
            {
                await _transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await RollbackTransactionAsync();
                _logger.LogError(ex, "Failed to commit transaction");
                throw new DataAccessException("Failed to commit transaction", ex);
            }
            finally
            {
                await _transaction.DisposeAsync();
            }
        }

        public async Task RollbackTransactionAsync()
        {
            try
            {
                await _transaction.RollbackAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to rollback transaction");
                throw new DataAccessException("Failed to rollback transaction", ex);
            }
            finally
            {
                await _transaction.DisposeAsync();
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}