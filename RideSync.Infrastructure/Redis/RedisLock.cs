using RideSync.Application.Interfaces.Services;
using StackExchange.Redis;

namespace RideSync.Infrastructure.Redis;

/// <summary>
/// Single-instance Redis lock (the "SET NX PX" pattern).
///  - Acquire: SET lock:{resource} {uniqueToken} NX PX {ttl}   -> atomic "create if absent" with auto-expiry,
///             so a crashed holder can never deadlock the system.
///  - Release: Lua script "delete only if value == my token"    -> a slow holder whose TTL expired can't
///             delete the lock that now belongs to somebody else.
/// </summary>
public class RedisLock(IConnectionMultiplexer redis) : IDistributedLock
{
    public async Task<IAsyncDisposable?> AcquireAsync(string resource, TimeSpan ttl, TimeSpan wait, CancellationToken ct = default)
    {
        var db = redis.GetDatabase();
        var key = $"lock:{resource}";
        var token = Guid.NewGuid().ToString("N");
        var deadline = DateTime.UtcNow + wait;
        var delay = 10;

        while (true)
        {
            if (await db.StringSetAsync(key, token, ttl, When.NotExists))
                return new RedisLockHandle(db, key, token);

            if (DateTime.UtcNow >= deadline) return null;
            // jittered backoff avoids all waiters hammering Redis in lock-step
            await Task.Delay(delay + Random.Shared.Next(0, 10), ct);
            delay = Math.Min(delay * 2, 100);
        }
    }
}
