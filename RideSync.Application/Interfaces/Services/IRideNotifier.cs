using RideSync.Domain.Entities;

namespace RideSync.Application.Interfaces.Services;

/// <summary>
/// Port: transport-agnostic realtime notifications. Handlers raise events through this interface;
/// the Web host adapts it to SignalR. Single responsibility: the notification contract —
/// business logic never knows about hubs, groups or connections.
/// </summary>
public interface IRideNotifier
{
    Task NewRide(Ride ride);          // → online drivers near the pickup
    Task RideTaken();                 // → all drivers: their request list is stale
    Task RideChanged(Ride ride);      // → the rider and the driver of that ride
}
