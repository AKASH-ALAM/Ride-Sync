using RideSync.Application.Common;
using RideSync.Application.Common.Exceptions;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// <summary>
/// Accepts a ride — THE race condition, defended in two layers:
///  Layer 1: Redis locks (ride lock, then driver lock — consistent order, no deadlock) serialize competitors.
///  Layer 2: SQL Server rowversion optimistic concurrency — if a lock ever fails (TTL expiry, Redis failover),
///           the loser's UPDATE matches 0 rows and the unit of work throws ConcurrencyConflictException.
/// Lock = ordering/efficiency, DB check = correctness. Also enforces vehicle-class match and one active ride per driver.
/// Single responsibility: this one use case (driver accepts ride).
/// </summary>
public class AcceptRideCommandHandler(IUnitOfWork uow, IDistributedLock locks, IRideCache cache, IRideNotifier notifier)
    : IRequestHandler<AcceptRideCommand, Result<Ride>>
{
    private static readonly TimeSpan LockTtl = TimeSpan.FromSeconds(5), LockWait = TimeSpan.FromSeconds(3);

    public async Task<Result<Ride>> Handle(AcceptRideCommand cmd, CancellationToken ct)
    {
        await using var rideLock = await locks.AcquireAsync($"ride:{cmd.RideId}", LockTtl, LockWait, ct);
        if (rideLock is null) return Result<Ride>.Fail(Outcome.Busy, "Ride is being processed, try again");

        // Second lock: a driver can't take two rides at once. Always acquired AFTER the ride lock → consistent order → no deadlock.
        await using var driverLock = await locks.AcquireAsync($"driver:{cmd.DriverId}", LockTtl, LockWait, ct);
        if (driverLock is null) return Result<Ride>.Fail(Outcome.Busy, "Busy, try again");

        var ride = await uow.Rides.GetByIdAsync(cmd.RideId, tracked: true);
        if (ride is null) return Result<Ride>.Fail(Outcome.NotFound, "Ride not found");
        if (ride.Status != RideStatus.Pending) return Result<Ride>.Fail(Outcome.Conflict, "Ride was already taken by another driver");

        var vehicle = await uow.Users.GetVehicleTypeAsync(cmd.DriverId);
        if (vehicle is not null && vehicle != ride.VehicleType)
        {
            var rideVehName = Pricing.Vehicles.TryGetValue(ride.VehicleType, out var rv) ? rv.Name : ride.VehicleType;
            var driverVehName = Pricing.Vehicles.TryGetValue(vehicle, out var dv) ? dv.Name : vehicle;
            return Result<Ride>.Fail(Outcome.Invalid, $"This is a {rideVehName} ride — your vehicle is a {driverVehName}");
        }

        if (await uow.Rides.HasActiveRideForDriverAsync(cmd.DriverId))
            return Result<Ride>.Fail(Outcome.Conflict, "You already have an active ride");

        ride.DriverId = cmd.DriverId; ride.Status = RideStatus.Accepted; ride.AcceptedAt = DateTime.UtcNow;

        try { await uow.SaveChangesAsync(ct); }
        catch (ConcurrencyConflictException) { return Result<Ride>.Fail(Outcome.Conflict, "Ride was just taken by another driver"); }

        await cache.InvalidateAsync(RideKeys.Available);
        await notifier.RideChanged(ride);
        await notifier.RideTaken();
        return Result<Ride>.Success(ride);
    }
}
