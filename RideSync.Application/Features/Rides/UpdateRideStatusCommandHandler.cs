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
/// Moves a ride through its lifecycle (arrived → in-progress → completed, or cancelled).
/// The per-ride Redis lock serializes transitions; completing a ride and paying the driver is ONE
/// database transaction (status + rider debit/cash-fallback + driver credit + ledger rows commit together).
/// Single responsibility: ride status transitions (+ the payout that completion triggers).
/// </summary>
public class UpdateRideStatusCommandHandler(IUnitOfWork uow, IDistributedLock locks, IRideCache cache, IRideNotifier notifier)
    : IRequestHandler<UpdateRideStatusCommand, Result<Ride>>
{
    private static readonly TimeSpan LockTtl = TimeSpan.FromSeconds(5), LockWait = TimeSpan.FromSeconds(3);

    private static readonly Dictionary<string, string[]> Transitions = new()
    {
        [RideStatus.Pending] = [RideStatus.Cancelled],
        [RideStatus.Accepted] = [RideStatus.DriverArrived, RideStatus.Cancelled],
        [RideStatus.DriverArrived] = [RideStatus.InProgress, RideStatus.Cancelled],
        [RideStatus.InProgress] = [RideStatus.Completed],
    };

    public async Task<Result<Ride>> Handle(UpdateRideStatusCommand cmd, CancellationToken ct)
    {
        await using var gate = await locks.AcquireAsync($"ride:{cmd.RideId}", LockTtl, LockWait, ct);
        if (gate is null) return Result<Ride>.Fail(Outcome.Busy, "Ride is being processed, try again");

        var ride = await uow.Rides.GetByIdAsync(cmd.RideId, tracked: true);
        if (ride is null) return Result<Ride>.Fail(Outcome.NotFound, "Ride not found");
        if (ride.RiderId != cmd.UserId && ride.DriverId != cmd.UserId) return Result<Ride>.Fail(Outcome.Forbidden, "Not your ride");
        if (!Transitions.TryGetValue(ride.Status, out var allowed) || !allowed.Contains(cmd.NewStatus))
            return Result<Ride>.Fail(Outcome.Invalid, $"Cannot change status from {ride.Status} to {cmd.NewStatus}");
        if (cmd.NewStatus != RideStatus.Cancelled && ride.DriverId != cmd.UserId)
            return Result<Ride>.Fail(Outcome.Forbidden, "Only the driver can advance the ride");

        // Completing a ride and paying the driver is ONE transaction: either both happen or neither (no "completed but unpaid" ride).
        await using var tx = await uow.BeginTransactionAsync(ct);
        ride.Status = cmd.NewStatus;
        if (cmd.NewStatus == RideStatus.Completed) ride.CompletedAt = DateTime.UtcNow;
        try { await uow.SaveChangesAsync(ct); }
        catch (ConcurrencyConflictException) { return Result<Ride>.Fail(Outcome.Conflict, "Ride changed concurrently, retry"); }

        if (cmd.NewStatus == RideStatus.Completed && ride.DriverId is { } driver)
        {
            var cents = (long)Math.Round(ride.Fare * 100);
            var cash = ride.PaymentMethod == "cash";
            // Wallet ride: atomic debit of the rider (one UPDATE … WHERE Balance >= fare). If the rider can no longer cover it, settle in cash.
            if (!cash && !await uow.Users.TryDebitAtomicAsync(ride.RiderId, cents))
            {
                cash = true;
                ride.PaymentMethod = "cash";
                await uow.SaveChangesAsync(ct);
            }
            else if (!cash)
            {
                uow.Transactions.Add(new WalletTransaction { UserId = ride.RiderId, RideId = ride.Id, Type = "debit", AmountCents = cents, Description = "Ride payment" });
                await uow.SaveChangesAsync(ct);
            }
            // The driver's earnings are credited to their wallet for EVERY completed ride.
            await uow.Users.CreditAtomicAsync(driver, cents);
            uow.Transactions.Add(new WalletTransaction { UserId = driver, RideId = ride.Id, Type = "credit", AmountCents = cents, Description = cash ? "Ride earning (cash trip)" : "Ride earning" });
            await uow.SaveChangesAsync(ct);
        }
        await tx.CommitAsync(ct);
        await cache.InvalidateAsync(RideKeys.Available);
        await notifier.RideChanged(ride);
        if (cmd.NewStatus == RideStatus.Cancelled) await notifier.RideTaken();   // list of open requests changed for drivers
        return Result<Ride>.Success(ride);
    }
}
