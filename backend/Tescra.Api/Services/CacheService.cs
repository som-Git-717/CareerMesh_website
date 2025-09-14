using Microsoft.Extensions.Caching.Memory;
using StackExchange.Redis;
using System.Text.Json;

namespace Tescra.Api.Services;

public interface ICacheService
{
    Task<T?> GetAsync<T>(string key);
    Task SetAsync<T>(string key, T value, TimeSpan ttl);
    Task RemoveAsync(string key);
}

public class CacheService : ICacheService
{
    private readonly IMemoryCache _memory;
    private readonly IConnectionMultiplexer? _redis;

    public CacheService(IMemoryCache memory, IConnectionMultiplexer? redis = null)
    {
        _memory = memory;
        _redis = redis;
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        if (_redis != null)
        {
            var db = _redis.GetDatabase();
            var val = await db.StringGetAsync(key);
            if (val.HasValue)
                return JsonSerializer.Deserialize<T>(val!);
            return default;
        }
        else
        {
            return _memory.TryGetValue(key, out T? value) ? value : default;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan ttl)
    {
        if (_redis != null)
        {
            var db = _redis.GetDatabase();
            var json = JsonSerializer.Serialize(value);
            await db.StringSetAsync(key, json, ttl);
        }
        else
        {
            _memory.Set(key, value, ttl);
        }
    }

    public async Task RemoveAsync(string key)
    {
        if (_redis != null)
        {
            await _redis.GetDatabase().KeyDeleteAsync(key);
        }
        else
        {
            _memory.Remove(key);
        }
    }
}

