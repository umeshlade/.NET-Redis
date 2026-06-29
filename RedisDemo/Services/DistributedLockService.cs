using StackExchange.Redis;
using System;
using System.Threading.Tasks;

public class DistributedLockService
{
    private readonly IConnectionMultiplexer _mux;
    public DistributedLockService(IConnectionMultiplexer mux) => _mux = mux;

    public async Task<bool> AcquireLockAsync(string key, string value, TimeSpan expiry)
    {
        var db = _mux.GetDatabase();
        return await db.StringSetAsync(key, value, expiry, when: When.NotExists);
    }

    public async Task<bool> ReleaseLockAsync(string key, string value)
    {
        var db = _mux.GetDatabase();
        const string lua = @"
if redis.call('get', KEYS[1]) == ARGV[1] then
    return redis.call('del', KEYS[1])
else
    return 0
end";
        var result = (int)await db.ScriptEvaluateAsync(lua, new RedisKey[] { key }, new RedisValue[] { value });
        return result == 1;
    }
}
