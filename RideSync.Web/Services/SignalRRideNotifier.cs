using Microsoft.AspNetCore.SignalR;
using RideSync.Application.Interfaces.Services;
using RideSync.Domain.Entities;

namespace RideSync.Web.Services;

/// <summary>
/// Web adapter for the Application port IRideNotifier: pushes ride events to SignalR clients
/// (nearby drivers on new ride, all drivers when a ride is taken, the ride's parties on change).
/// Single responsibility: server → client notification only — receiving client events is RideHub's job.
/// Failures are logged, never thrown into business logic (a dropped push must not fail the ride operation).
/// </summary>
public class SignalRRideNotifier(IHubContext<RideHub> hub, IDriverPresence presence, ILogger<SignalRRideNotifier> log) : IRideNotifier
{
    public async Task NewRide(Ride ride)
    {
        try
        {
            var near = await presence.NearbyAsync(ride.PickupLat, ride.PickupLng, 15);
            if (near.Count > 0) await hub.Clients.Users(near.Select(x => x.ToString())).SendAsync("Refresh");
        }
        catch (Exception ex) { log.LogWarning(ex, "NewRide notification failed"); }
    }

    public async Task RideTaken()
    {
        try { await hub.Clients.Group("drivers").SendAsync("Refresh"); }
        catch (Exception ex) { log.LogWarning(ex, "RideTaken notification failed"); }
    }

    public async Task RideChanged(Ride ride)
    {
        try
        {
            var users = new List<string> { ride.RiderId.ToString() };
            if (ride.DriverId is { } d) users.Add(d.ToString());
            await hub.Clients.Users(users).SendAsync("Refresh");
        }
        catch (Exception ex) { log.LogWarning(ex, "RideChanged notification failed"); }
    }
}
