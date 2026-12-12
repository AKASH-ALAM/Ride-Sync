using RideSync.Application.Interfaces.Services;
using StackExchange.Redis;

namespace RideSync.Infrastructure.Redis;

/// <summary>
/// One acquired Redis lock: releasing runs the compare-and-delete Lua script, so a slow holder whose TTL
/// expired can never delete the lock that now belongs to somebody else.
/// Single responsibility: releasing this one lock (extracted from RedisLock so each file holds one class).
/// </summary>
internal sealed class RedisLockHandle(IDatabase db, string key, string token) : IAsyncDisposable
{
    private const string ReleaseScript = """
        if redis.call('GET', KEYS[1]) == ARGV[1] then return redis.call('DEL', KEYS[1]) else return 0 end
        """;

    public async ValueTask DisposeAsync() =>
        await db.ScriptEvaluateAsync(ReleaseScript, [(RedisKey)key], [(RedisValue)token]);
}
