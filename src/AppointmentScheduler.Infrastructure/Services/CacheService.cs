using System.Text.Json;
using AppointmentScheduler.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace AppointmentScheduler.Infrastructure.Services;

public class CacheService : ICacheService
{
    private readonly IConnectionMultiplexer _redis; // The IConnectionMultiplexer interface from the StackExchange.Redis library is used to manage the connection to the Redis server. It provides methods for getting database instances and performing operations on the Redis cache.
    private readonly ILogger<CacheService> _logger;
    private readonly IDatabase _db; // The IDatabase interface represents a Redis database and provides methods for performing various cache operations such as getting, setting, and removing cache entries. It is obtained from the IConnectionMultiplexer instance and is used throughout the CacheService to interact with the Redis cache.

    public CacheService(IConnectionMultiplexer redis, ILogger<CacheService> logger)
    {
        _redis = redis;
        _logger = logger;
        _db = redis.GetDatabase();
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var value = await _db.StringGetAsync(key);
            if (!value.HasValue) return default;
            return JsonSerializer.Deserialize<T>(value!); // Deserialize the JSON string back into the original object type when retrieving it from Redis. This allows for complex objects to be stored and retrieved from the cache seamlessly.
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache GET failed for key {Key}", key);
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(value); // Serialize the value to JSON format before storing it in Redis. This allows for complex objects to be stored as strings in the cache.
            await _db.StringSetAsync(key, json, expiry ?? TimeSpan.FromMinutes(10)); // Store the serialized value in Redis with an optional expiration time. If no expiration is provided, it defaults to 10 minutes.
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache SET failed for key {Key}", key);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            await _db.KeyDeleteAsync(key); // Remove a specific cache entry by its key. This is useful for invalidating cache entries when the underlying data changes, ensuring that stale data is not served from the cache.
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache REMOVE failed for key {Key}", key);
        }
    }

    public async Task RemoveByPatternAsync(string pattern, CancellationToken cancellationToken = default)
    {
        try
        {
            var server = _redis.GetServer(_redis.GetEndPoints().First()); // Get the Redis server instance to perform operations that require server access, such as retrieving keys based on a pattern.
            var keys = server.Keys(pattern: pattern).ToArray(); // Retrieve all keys that match the specified pattern. This allows for bulk removal of cache entries that share a common key prefix or pattern, which is useful for invalidating related cache entries when data changes.
            if (keys.Length > 0)
                await _db.KeyDeleteAsync(keys); // Remove all keys that match the pattern from Redis. This is an efficient way to invalidate multiple cache entries at once without needing to know each individual key.
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache REMOVE BY PATTERN failed for pattern {Pattern}", pattern);
        }
    }
}

// The CacheService class provides methods to interact with a Redis cache, including getting, setting, and removing cache entries. It uses the StackExchange.Redis library to communicate with Redis and includes error handling to log any issues that occur during cache operations. The RemoveByPatternAsync method allows for bulk removal of cache entries based on a key pattern, which is useful for invalidating related cache entries when data changes.
