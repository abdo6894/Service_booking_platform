using MediatR;
using Microsoft.Extensions.Logging;
using ServiceBookingPlatform.Application.Interfaces;
using System.Text.Json;

namespace ServiceBookingPlatform.Application.Common.Behaviors
{

    public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly ICacheService _cacheService;
        private readonly ILogger<CachingBehavior<TRequest, TResponse>> _logger;

        public CachingBehavior(ICacheService cacheService, ILogger<CachingBehavior<TRequest, TResponse>> logger)
        {
            _cacheService = cacheService;
            _logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {

            if (request is not ICacheable cacheableRequest)
            {
                return await next();
            }

            var cacheKey = cacheableRequest.CacheKey;
            var expiration = cacheableRequest.Expiration;

            var cachedResponse = await _cacheService.GetAsync<TResponse>(cacheKey, cancellationToken);

            if (cachedResponse != null)
            {
                _logger.LogInformation(
                    "Cache HIT for {RequestName} with key {CacheKey}",
                    typeof(TRequest).Name,
                    cacheKey);

                return cachedResponse;
            }

            _logger.LogInformation(
                "Cache MISS for {RequestName} with key {CacheKey}",
                typeof(TRequest).Name,
                cacheKey);
            var response = await next();

            await _cacheService.SetAsync(cacheKey, response, expiration, cancellationToken);

            _logger.LogInformation(
                "Cached response for {RequestName} with key {CacheKey} and expiration {Expiration}",
                typeof(TRequest).Name,
                cacheKey,
                expiration?.ToString() ?? "default");

            return response;
        }
    }
}
