using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// <summary>
/// DELIBERATELY BUGGY twin of AcceptRideCommandHandler, used only by the Race Lab to show the bug the real one prevents:
/// read → check → (window) → blind write, with no lock and no status/version guard, so many drivers "win" the same ride.
/// Single responsibility: demonstrate the race (never use for real accepts).
/// </summary>
public class UnsafeAcceptRideCommandHandler(IUnitOfWork uow) : IRequestHandler<UnsafeAcceptRideCommand, Result<Ride>>
{
    public async Task<Result<Ride>> Handle(UnsafeAcceptRideCommand cmd, CancellationToken ct)
    {
        var ride = await uow.Rides.GetByIdAsync(cmd.RideId);   // 1. READ (untracked snapshot)
        if (ride is null) return Result<Ride>.Fail(Outcome.NotFound, "Ride not found");
        if (ride.Status != RideStatus.Pending) return Result<Ride>.Fail(Outcome.Conflict, "Ride was already taken");
        await Task.Delay(50, ct);                              // 2. window where others pass the same check
        // 3. WRITE — blind update: no lock, no "WHERE status='pending'", no version → last writer wins, everyone told "success".
        await uow.Rides.UnsafeAssignAsync(cmd.RideId, cmd.DriverId);
        return Result<Ride>.Success(ride);
    }
}
