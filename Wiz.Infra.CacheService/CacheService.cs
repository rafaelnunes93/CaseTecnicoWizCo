using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;

namespace Wiz.Infra.CacheService
{

    [ExcludeFromCodeCoverage]
    public sealed class CacheService : ICacheService
    {
        private readonly IMemoryCache _cache;
        private readonly ILogger<CacheService> _logger;


        private static readonly ConcurrentDictionary<string, byte> _keys = new();


        private static readonly MemoryCacheEntryOptions CACHE_OPTIONS = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30),
            SlidingExpiration = TimeSpan.FromMinutes(5)
        };

        public CacheService(IMemoryCache cache, ILogger<CacheService> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public Task SetAsync(string cacheTag, object cacheValue)
        {
            _logger.LogInformation("Creating cache\n\tTag: {Tag}", cacheTag);

            if (string.IsNullOrWhiteSpace(cacheTag) || cacheValue is null)
            {
                _logger.LogWarning("Cache not created: {Tag} or {Value} cannot be null", nameof(cacheTag), nameof(cacheValue));
                return Task.CompletedTask;
            }

            _cache.Set(cacheTag, cacheValue, CACHE_OPTIONS);
            _keys.TryAdd(cacheTag, 0);

            return Task.CompletedTask;
        }

        public Task<TResponse?> GetAsync<TResponse>(string cacheTag)
        {
            if (string.IsNullOrWhiteSpace(cacheTag))
                return Task.FromResult<TResponse?>(default);

            _logger.LogInformation("Retrieving Cache\n\tTag: {Tag}", cacheTag);

            var success = _cache.TryGetValue(cacheTag, out TResponse? value);

            _logger.LogInformation("Retrieving Cache\n\tTag: {Tag}\n\tSuccess: {Success}", cacheTag, success);

            return Task.FromResult(value);
        }

        public async Task<TResponse?> GetOrSetAsync<TResponse>(string cacheTag, Func<TResponse?> fallbackFunc)
        {
            if (string.IsNullOrWhiteSpace(cacheTag))
                return default;

            var cached = await GetAsync<TResponse>(cacheTag);
            if (cached is not null)
                return cached;

            _logger.LogInformation("Cache miss for tag: {Tag}, executing fallback", cacheTag);

            var result = fallbackFunc();
            if (result is not null)
            {
                _cache.Set(cacheTag, result, CACHE_OPTIONS);
                _keys.TryAdd(cacheTag, 0);
            }

            return result;
        }

        public async Task<TResponse?> GetOrSetAsync<TResponse>(string cacheTag, Func<Task<TResponse>> fallbackFuncAsync)
        {
            if (string.IsNullOrWhiteSpace(cacheTag))
                return default;

            var cached = await GetAsync<TResponse>(cacheTag);
            if (cached is not null)
                return cached;

            _logger.LogInformation("Cache miss for tag: {Tag}, executing async fallback", cacheTag);

            var result = await fallbackFuncAsync();
            if (result is not null)
            {
                _cache.Set(cacheTag, result, CACHE_OPTIONS);
                _keys.TryAdd(cacheTag, 0);
            }

            return result;
        }

        public Task RemoveAsync(string cacheTag)
        {
            if (string.IsNullOrWhiteSpace(cacheTag))
                return Task.CompletedTask;


            _cache.Remove(cacheTag);
            _keys.TryRemove(cacheTag, out _);


            foreach (var key in _keys.Keys.Where(k => k.StartsWith(cacheTag, StringComparison.Ordinal)))
            {
                _cache.Remove(key);
                _keys.TryRemove(key, out _);
                _logger.LogInformation("Deleted key (in-memory): {Key}", key);
            }

            return Task.CompletedTask;
        }

        public Task RemoveAsync(params string[] cacheTags)
        {
            var tasks = cacheTags.Select(RemoveAsync);
            return Task.WhenAll(tasks);
        }
    }
}
