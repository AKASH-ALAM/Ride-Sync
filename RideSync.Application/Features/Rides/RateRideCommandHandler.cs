using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// <summary>
/// Rates a completed ride exactly once: ONE atomic UPDATE ... WHERE DriverRating IS NULL decides the winner —
/// a read-then-write check would let a double-click rate twice and double-count the driver's aggregate.
/// Single responsibility: this one use case (rating submission).
/// </summary>
public class RateRideCommandHandler(IUnitOfWork uow) : IRequestHandler<RateRideCommand, Result<int>>
{
    public async Task<Result<int>> Handle(RateRideCommand cmd, CancellationToken ct)
    {
        if (cmd.Stars is < 1 or > 5) return Result<int>.Fail(Outcome.Invalid, "Rating must be 1–5");

        var rows = await uow.Rides.TryRateAtomicAsync(cmd.RideId, cmd.RiderId, cmd.Stars);
        if (rows == 0) return Result<int>.Fail(Outcome.Conflict, "This ride can't be rated (already rated, not completed, or not yours)");

        var driverId = await uow.Rides.GetDriverIdAsync(cmd.RideId);
        await uow.Users.BumpRatingAsync(driverId!.Value, cmd.Stars);
        return Result<int>.Success(cmd.Stars);
    }
}
