using Microsoft.Extensions.Caching.Distributed;
using ServiceBookingPlatform.Application.Interfaces;
using System.Text.Json;

namespace ServiceBookingPlatform.Infrastructure.Services
{
    /// <summary>
    /// Redis-based cache service implementation
    /// </summary>
    public class CacheService : ICacheService
    {
        private readonly IDistributedCache _distributedCache;
        private readonly TimeSpan _defaultExpiration = TimeSpan.FromMinutes(5);

        public CacheService(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
        }

        public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
        {
            var cachedValue = await _distributedCache.GetStringAsync(key, cancellationToken);

            if (string.IsNullOrEmpty(cachedValue))
                return null;

            try
            {
                return JsonSerializer.Deserialize<T>(cachedValue);
            }
            catch
            {
              
                await RemoveAsync(key, cancellationToken);
                return null;
            }
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default) where T : class
        {
            var serializedValue = JsonSerializer.Serialize(value);
            
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? _defaultExpiration
            };

            await _distributedCache.SetStringAsync(key, serializedValue, options, cancellationToken);
        }

        public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        {
            await _distributedCache.RemoveAsync(key, cancellationToken);
        }

        public async Task RemoveByPatternAsync(string pattern, CancellationToken cancellationToken = default)
        {

            if (!pattern.Contains('*'))
            {
                await RemoveAsync(pattern, cancellationToken);
            }
            

        }
    }
}
