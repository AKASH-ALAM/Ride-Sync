using RideSync.Domain.Entities;
namespace RideSync.Application.Interfaces.Services;

/// <summary>
/// Port: driver presence — who is online and where (implemented over Redis GEO + heartbeat in Infrastructure).
/// Single responsibility: presence tracking (update/offline/nearby) — no matching or notification policy.
/// </summary>
public interface IDriverPresence
{
    Task UpdateAsync(Guid driverId, double lat, double lng);
    Task GoOfflineAsync(Guid driverId);
    Task<int> OnlineCountAsync();
    Task<bool> IsOnlineAsync(Guid driverId);
    Task<List<Guid>> NearbyAsync(double lat, double lng, double radiusKm);
}
