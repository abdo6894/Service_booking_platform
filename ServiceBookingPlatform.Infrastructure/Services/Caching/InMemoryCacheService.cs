using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceBookingPlatform.Application.Interfaces;
using System.Text.RegularExpressions;

namespace ServiceBookingPlatform.Infrastructure.Services.Caching
{

    public class InMemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger<InMemoryCacheService> _logger;
        private readonly TimeSpan _defaultExpiration = TimeSpan.FromMinutes(5);
        
  
        private readonly HashSet<string> _cacheKeys = new();
        private readonly object _lock = new();

        public InMemoryCacheService(
            IMemoryCache memoryCache,
            ILogger<InMemoryCacheService> logger)
        {
            _memoryCache = memoryCache;
            _logger = logger;
        }

        public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
        {
            if (_memoryCache.TryGetValue(key, out T? value))
            {
                _logger.LogDebug("Cache HIT for key: {Key}", key);
                return Task.FromResult(value);
            }

            _logger.LogDebug("Cache MISS for key: {Key}", key);
            return Task.FromResult<T?>(null);
        }

        public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default) where T : class
        {
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? _defaultExpiration
            };

            cacheOptions.RegisterPostEvictionCallback((k, v, reason, state) =>
            {
                lock (_lock)
                {
                    _cacheKeys.Remove(k.ToString()!);
                }
                
                _logger.LogTrace("Cache entry evicted for key: {Key}, Reason: {Reason}", k, reason);
            });

            _memoryCache.Set(key, value, cacheOptions);


            lock (_lock)
            {
                _cacheKeys.Add(key);
            }

            _logger.LogDebug("Cached value for key: {Key} with expiration: {Expiration}",
                key, expiration ?? _defaultExpiration);

            return Task.CompletedTask;
        }

        public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        {
            _memoryCache.Remove(key);

            lock (_lock)
            {
                _cacheKeys.Remove(key);
            }

            _logger.LogDebug("Removed cache for key: {Key}", key);

            return Task.CompletedTask;
        }

        public Task RemoveByPatternAsync(string pattern, CancellationToken cancellationToken = default)
        {

            var regexPattern = "^" + Regex.Escape(pattern)
                .Replace("\\*", ".*")
                .Replace("\\?", ".") + "$";

            var regex = new Regex(regexPattern, RegexOptions.Compiled);

            List<string> keysToRemove;

            lock (_lock)
            {
                keysToRemove = _cacheKeys.Where(k => regex.IsMatch(k)).ToList();
            }


            foreach (var key in keysToRemove)
            {
                _memoryCache.Remove(key);
            }


            lock (_lock)
            {
                foreach (var key in keysToRemove)
                {
                    _cacheKeys.Remove(key);
                }
            }

            _logger.LogInformation("Removed {Count} cache entries by pattern: {Pattern}",
                keysToRemove.Count, pattern);

            return Task.CompletedTask;
        }
    }
}
