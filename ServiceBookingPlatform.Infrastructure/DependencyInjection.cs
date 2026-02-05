using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiceBookingPlatform.Domain.Interfaces;
using ServiceBookingPlatform.Infrastructure.Persistence.Data;
using ServiceBookingPlatform.Infrastructure.Persistence.Repositories;
using StackExchange.Redis;

namespace ServiceBookingPlatform.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // ========== Database ==========
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

            // ========== Logging ==========
            services.AddLogging();

            // ========== Repositories (NO UnitOfWork) ==========
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IServiceRepository, ServiceRepository>();
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IReviewRepository, ReviewRepository>();
            services.AddScoped<IAddressRepository, AddressRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();

            // ========== Caching ==========
            services.AddCaching(configuration);

            return services;
        }

        /// <summary>
        /// Configure Caching (Hybrid: In-Memory L1 + Redis L2)
        /// </summary>
        private static IServiceCollection AddCaching(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var cacheSettings = configuration.GetSection("CacheSettings");
            var useRedis = cacheSettings.GetValue<bool>("UseRedis", false);

            if (useRedis)
            {
                // ========== Redis L2 Cache (Distributed) ==========
                var redisConnection = configuration.GetConnectionString("Redis")
                    ?? throw new InvalidOperationException("Redis connection string is missing");

                // Add StackExchange Redis Cache
                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = redisConnection;
                    options.InstanceName = cacheSettings.GetValue<string>("RedisInstanceName", "ServiceBooking:");
                });

                // Register Redis Connection (for pattern-based operations)
                services.AddSingleton<IConnectionMultiplexer>(sp =>
                    ConnectionMultiplexer.Connect(redisConnection));

                // ========== Hybrid Cache Service (In-Memory L1 + Redis L2) ==========
                services.AddMemoryCache(); // L1 Cache
                services.AddSingleton<ICacheService, HybridCacheService>();
            }
            else
            {
                // ========== In-Memory Only (Development) ==========
                services.AddMemoryCache();
                services.AddSingleton<ICacheService, InMemoryCacheService>();
            }

            return services;
        }
    }
}