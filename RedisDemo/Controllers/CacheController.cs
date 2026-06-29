using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

[ApiController]
[Route("[controller]")]
public class CacheController : ControllerBase
{
    private readonly RedisCacheService _cache;
    private readonly DistributedLockService _lockService;

    public CacheController(RedisCacheService cache, DistributedLockService lockService)
    {
        _cache = cache;
        _lockService = lockService;
    }

    [HttpGet("{key}")]
    public async Task<IActionResult> Get(string key)
    {
        var val = await _cache.GetAsync<string>(key);
        if (val == null) return NotFound();
        return Ok(val);
    }

    [HttpPost("{key}")]
    public async Task<IActionResult> Set(string key, [FromBody] string value, [FromQuery] int ttlSeconds = 300)
    {
        await _cache.SetAsync(key, value, TimeSpan.FromSeconds(ttlSeconds));
        return NoContent();
    }

    [HttpGet("compute/{key}")]
    public async Task<IActionResult> ComputeCached(string key)
    {
        var existing = await _cache.GetAsync<string>(key);
        if (existing != null) return Ok(new { value = existing, cached = true });

        var lockKey = $"lock:{key}";
        var lockValue = Guid.NewGuid().ToString();
        var gotLock = await _lockService.AcquireLockAsync(lockKey, lockValue, TimeSpan.FromSeconds(10));
        if (!gotLock)
        {
            await Task.Delay(200);
            var val = await _cache.GetAsync<string>(key);
            if (val != null) return Ok(new { value = val, cached = true });
            return StatusCode(503, "Resource busy, try again");
        }

        try
        {
            await Task.Delay(500);
            var result = DateTime.UtcNow.ToString("o");
            await _cache.SetAsync(key, result, TimeSpan.FromMinutes(5));
            return Ok(new { value = result, cached = false });
        }
        finally
        {
            await _lockService.ReleaseLockAsync(lockKey, lockValue);
        }
    }
}
