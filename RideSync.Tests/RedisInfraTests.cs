using Microsoft.Extensions.Logging.Abstractions;
using RideSync.Infrastructure.Redis;
using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Facades;
using RideSync.Application.Features.Rides;
using RideSync.Application.Features.Users;
using RideSync.Application.Features.Wallet;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using RideSync.Web.Services;
using StackExchange.Redis;

namespace RideSync.Tests;

public class RedisInfraTests
{
    private static IConnectionMultiplexer Redis() => ConnectionMultiplexer.Connect("localhost:6379");

    [Fact]
    public async Task Distributed_lock_gives_mutual_exclusion()
    {
        var @lock = new RedisLock(Redis());
        var key = $"test-{Guid.NewGuid():N}";
        var counter = 0;                     // deliberately NOT thread-safe
        await Task.WhenAll(Enumerable.Range(0, 50).Select(async _ =>
        {
            await using var h = await @lock.AcquireAsync(key, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(30));
            Assert.NotNull(h);
            var read = counter; await Task.Delay(2); counter = read + 1;   // classic lost update if two get in
        }));
        Assert.Equal(50, counter);
    }

    [Fact]
    public async Task Lock_times_out_when_held_and_frees_on_dispose()
    {
        var @lock = new RedisLock(Redis());
        var key = $"test-{Guid.NewGuid():N}";
        var first = await @lock.AcquireAsync(key, TimeSpan.FromSeconds(5), TimeSpan.Zero);
        Assert.NotNull(first);
        Assert.Null(await @lock.AcquireAsync(key, TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(50)));
        await first!.DisposeAsync();
        Assert.NotNull(await @lock.AcquireAsync(key, TimeSpan.FromSeconds(5), TimeSpan.Zero));
    }

    [Fact]
    public async Task Expired_lock_holder_cannot_release_the_new_owners_lock()
    {
        var @lock = new RedisLock(Redis());
        var key = $"test-{Guid.NewGuid():N}";
        var slow = await @lock.AcquireAsync(key, TimeSpan.FromMilliseconds(100), TimeSpan.Zero);
        await Task.Delay(200);                                              // slow holder's TTL expires
        var fresh = await @lock.AcquireAsync(key, TimeSpan.FromSeconds(5), TimeSpan.Zero);
        Assert.NotNull(fresh);
        await slow!.DisposeAsync();                                         // late release must be a no-op (token mismatch)
        Assert.Null(await @lock.AcquireAsync(key, TimeSpan.FromSeconds(5), TimeSpan.Zero)); // still held by `fresh`
    }

    [Fact]
    public async Task Rate_limiter_admits_exactly_limit_under_concurrency()
    {
        var rl = new RedisRateLimiter(Redis(), NullLogger<RedisRateLimiter>.Instance);
        var key = $"test-{Guid.NewGuid():N}";
        var results = await Task.WhenAll(Enumerable.Range(0, 100).Select(_ => rl.CheckAsync(key, 10, TimeSpan.FromSeconds(30))));
        Assert.Equal(10, results.Count(r => r.Allowed));     // atomic Lua → never 11
    }

    [Fact]
    public async Task Rate_limiter_window_slides()
    {
        var rl = new RedisRateLimiter(Redis(), NullLogger<RedisRateLimiter>.Instance);
        var key = $"test-{Guid.NewGuid():N}";
        for (var i = 0; i < 3; i++) Assert.True((await rl.CheckAsync(key, 3, TimeSpan.FromMilliseconds(400))).Allowed);
        var blocked = await rl.CheckAsync(key, 3, TimeSpan.FromMilliseconds(400));
        Assert.False(blocked.Allowed); Assert.True(blocked.RetryAfter > TimeSpan.Zero);
        await Task.Delay(450);
        Assert.True((await rl.CheckAsync(key, 3, TimeSpan.FromMilliseconds(400))).Allowed);
    }
}
