using Microsoft.Extensions.DependencyInjection;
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

namespace RideSync.Tests;

/// Integration test for driver presence (Redis GEO + heartbeat): only online drivers inside the
/// radius are found, and going offline removes a driver immediately.
public class PresenceTests
{
    [Fact]
    public async Task Only_online_drivers_inside_the_radius_are_found_and_offline_drivers_disappear()
    {
        using var f = new WebFactory();                                    // flushes Redis DB 15
        var presence = f.Services.GetRequiredService<DriverPresence>();
        var near = Guid.NewGuid(); var far = Guid.NewGuid();
        await presence.UpdateAsync(near, 23.7500, 90.3800);               // ~1 km from pickup
        await presence.UpdateAsync(far, 22.3569, 91.7832);                // Chattogram, ~200 km away

        var found = await presence.NearbyAsync(23.7461, 90.3742, 5);
        Assert.Contains(near, found); Assert.DoesNotContain(far, found);
        Assert.Equal(2, await presence.OnlineCountAsync());

        await presence.GoOfflineAsync(near);
        Assert.DoesNotContain(near, await presence.NearbyAsync(23.7461, 90.3742, 5));
        Assert.False(await presence.IsOnlineAsync(near));
    }
}
