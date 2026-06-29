using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using System.Threading.Tasks;
using System;

public class RedisCacheService
{
    private readonly IDistributedCache _cache;
    private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public RedisCacheService(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? ttl = null)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(value, _jsonOptions);
        var options = new DistributedCacheEntryOptions();
        if (ttl.HasValue) options.SetAbsoluteExpiration(ttl.Value);
        await _cache.SetAsync(key, bytes, options);
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        var data = await _cache.GetAsync(key);
        if (data == null) return default;
        return JsonSerializer.Deserialize<T>(data, _jsonOptions);
    }

    public async Task RemoveAsync(string key) => await _cache.RemoveAsync(key);
}
