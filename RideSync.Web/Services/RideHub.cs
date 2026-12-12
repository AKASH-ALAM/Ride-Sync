using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RideSync.Application.Interfaces.Services;
using RideSync.Infrastructure.Data;
using RideSync.Domain.Entities;

namespace RideSync.Web.Services;

/// <summary>
/// The SignalR endpoint (client → server): driver presence + live location relay to the trip's rider.
/// Single responsibility: this realtime endpoint only — publishing ride events to clients is
/// SignalRRideNotifier's job (the IRideNotifier adapter), presence storage is DriverPresence's job.
/// Authenticated via the same cookie as MVC; Clients.User(id) targets every tab of that user.
/// </summary>
public class RideHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        if (Context.User?.IsInRole(Roles.Driver) == true) await Groups.AddToGroupAsync(Context.ConnectionId, "drivers");
        await base.OnConnectedAsync();
    }

    public Task GoOnline(double lat, double lng) => Update(lat, lng, null);

    public async Task GoOffline() => await Presence.GoOfflineAsync(Me);

    /// Heartbeat + position (every ~3 s while online). If the driver is on a trip, relay the position to that trip's rider.
    public async Task UpdateLocation(double lat, double lng, Guid? rideId) => await Update(lat, lng, rideId);

    private async Task Update(double lat, double lng, Guid? rideId)
    {
        if (Context.User?.IsInRole(Roles.Driver) != true || lat is < -90 or > 90 || lng is < -180 or > 180) return;
        await Presence.UpdateAsync(Me, lat, lng);
        if (rideId is { } rid)
        {
            var riderId = await Db.Rides.AsNoTracking().Where(r => r.Id == rid && r.DriverId == Me).Select(r => (Guid?)r.RiderId).FirstOrDefaultAsync();
            if (riderId is { } rider) await Clients.User(rider.ToString()).SendAsync("DriverLocation", new { rideId = rid, lat, lng });
        }
    }

    private Guid Me => Guid.Parse(Context.UserIdentifier!);
    private IDriverPresence Presence => Context.GetHttpContext()!.RequestServices.GetRequiredService<IDriverPresence>();
    private AppDb Db => Context.GetHttpContext()!.RequestServices.GetRequiredService<AppDb>();
}
