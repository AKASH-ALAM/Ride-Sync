using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Features.Rides;
using RideSync.Application.Features.Users;
using RideSync.Application.Features.Wallet;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Facades;

/// <summary>
/// Back-compat facade for rides: the original service-shaped API, now a thin wrapper that dispatches
/// CQRS commands/queries through MediatR. Single responsibility: keep the Race Lab and the xUnit suite
/// calling the familiar surface — all logic lives in Features/Rides handlers.
/// </summary>
public class RideService(ISender sender)
{
    public const string AvailableKey = RideKeys.Available;

    public Task<Result<Estimate>> EstimateAsync(double plat, double plng, double dlat, double dlng) =>
        sender.Send(new EstimateRideQuery(plat, plng, dlat, dlng));

    public Task<Result<Ride>> RequestAsync(Guid riderId, RideRequestInput i, string? idemKey) =>
        sender.Send(new RequestRideCommand(riderId, i, idemKey));

    public Task<Result<Ride>> AcceptAsync(Guid rideId, Guid driverId) =>
        sender.Send(new AcceptRideCommand(rideId, driverId));

    public Task<Result<Ride>> UnsafeAcceptAsync(Guid rideId, Guid driverId) =>
        sender.Send(new UnsafeAcceptRideCommand(rideId, driverId));

    public Task<Result<Ride>> UpdateStatusAsync(Guid rideId, Guid userId, string newStatus) =>
        sender.Send(new UpdateRideStatusCommand(rideId, userId, newStatus));

    public Task<Result<int>> RateAsync(Guid rideId, Guid riderId, int stars) =>
        sender.Send(new RateRideCommand(rideId, riderId, stars));

    public Task<List<AvailableRide>> AvailableAsync(string? driverVehicle = null) =>
        sender.Send(new GetAvailableRidesQuery(driverVehicle));

    public Task<Ride?> ActiveAsync(Guid userId) => sender.Send(new GetActiveRideQuery(userId));

    public Task<Ride?> UnratedAsync(Guid riderId) => sender.Send(new GetUnratedRideQuery(riderId));

    public Task<List<Ride>> HistoryAsync(Guid userId, int take = 50) => sender.Send(new GetRideHistoryQuery(userId, take));

    public Task<Ride?> GetForUserAsync(Guid rideId, Guid userId) => sender.Send(new GetRideForUserQuery(rideId, userId));
}
