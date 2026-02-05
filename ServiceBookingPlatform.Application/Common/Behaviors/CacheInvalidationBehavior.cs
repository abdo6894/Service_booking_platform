using MediatR;
using Microsoft.Extensions.Logging;
using ServiceBookingPlatform.Application.Interfaces;

namespace ServiceBookingPlatform.Application.Common.Behaviors
{
    /// <summary>
    /// Cache invalidation behavior for commands that implement ICacheInvalidator
    /// Automatically invalidates cache after successful command execution
    /// </summary>
    public class CacheInvalidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly ICacheService _cacheService;
        private readonly ILogger<CacheInvalidationBehavior<TRequest, TResponse>> _logger;

        public CacheInvalidationBehavior(ICacheService cacheService, ILogger<CacheInvalidationBehavior<TRequest, TResponse>> logger)
        {
            _cacheService = cacheService;
            _logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            // Execute the command first
            var response = await next();

            // Check if request implements ICacheInvalidator
            if (request is not ICacheInvalidator invalidator)
            {
                return response;
            }

            // Invalidate cache keys
            foreach (var cacheKey in invalidator.CacheKeys)
            {
                if (cacheKey.Contains('*'))
                {
                    // Pattern-based invalidation
                    await _cacheService.RemoveByPatternAsync(cacheKey, cancellationToken);
                    
                    _logger.LogInformation(
                        "Cache invalidated by pattern {Pattern} for {RequestName}",
                        cacheKey,
                        typeof(TRequest).Name);
                }
                else
                {
                    // Exact key invalidation
                    await _cacheService.RemoveAsync(cacheKey, cancellationToken);
                    
                    _logger.LogInformation(
                        "Cache invalidated for key {CacheKey} by {RequestName}",
                        cacheKey,
                        typeof(TRequest).Name);
                }
            }

            return response;
        }
    }
}
