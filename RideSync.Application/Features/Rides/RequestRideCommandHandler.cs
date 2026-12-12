using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// <summary>
/// Creates a ride request. Orchestration order matters:
///  1) validate input + recompute the fare server-side (never trust the browser),
///  2) idempotency claim (double-click returns the first ride),
///  3) per-rider Redis lock around the "no active ride → create" check-then-act,
///  4) assemble the Ride with the Builder, persist, invalidate the available-list cache, notify nearby drivers.
/// Single responsibility: this one use case (booking).
/// </summary>
public class RequestRideCommandHandler(IUnitOfWork uow, IDistributedLock locks, IRideCache cache, IIdempotencyStore idem,
        IRideNotifier notifier, ISender sender)
    : IRequestHandler<RequestRideCommand, Result<Ride>>
{
    private static readonly TimeSpan LockTtl = TimeSpan.FromSeconds(5), LockWait = TimeSpan.FromSeconds(3);

    public async Task<Result<Ride>> Handle(RequestRideCommand cmd, CancellationToken ct)
    {
        var (riderId, i, idemKey) = (cmd.RiderId, cmd.Input, cmd.IdempotencyKey);
        if (string.IsNullOrWhiteSpace(i.Pickup) || string.IsNullOrWhiteSpace(i.Drop))
            return Result<Ride>.Fail(Outcome.Invalid, "Pickup and drop are required");
        if (!Pricing.Vehicles.TryGetValue(i.Vehicle ?? "", out var vehicle)) return Result<Ride>.Fail(Outcome.Invalid, "Choose a ride type");
        if (i.Payment is not ("cash" or "wallet")) return Result<Ride>.Fail(Outcome.Invalid, "Choose a payment method");

        // Fare is ALWAYS computed on the server from coordinates — never trusted from the browser.
        var est = await sender.Send(new EstimateRideQuery(i.PickupLat, i.PickupLng, i.DropLat, i.DropLng), ct);
        if (!est.Ok) return Result<Ride>.Fail(est.Outcome, est.Error!);
        var option = est.Value!.Options.First(o => o.Id == vehicle.Id);

        if (i.Payment == "wallet")
        {
            var bal = await uow.Users.GetBalanceCentsAsync(riderId);
            if (bal < (long)option.Fare * 100) return Result<Ride>.Fail(Outcome.Invalid, "Not enough wallet balance — add money or pay cash");
        }

        // 1) Idempotency: double-click / refresh-resubmit of the same booking returns the first ride instead of making a second.
        var key = idemKey is null ? null : $"{riderId}:{idemKey}";
        if (key is not null)
        {
            var (claimed, existing) = await idem.TryClaimAsync(key);
            if (!claimed)
            {
                if (Guid.TryParse(existing, out var rid) && await uow.Rides.GetByIdAsync(rid) is { } ride)
                    return Result<Ride>.Success(ride);
                return Result<Ride>.Fail(Outcome.Conflict, "This request is already being processed");
            }
        }

        try
        {
            // 2) Per-rider lock: "no active ride?" → "create ride" is check-then-act; two tabs could both pass the check.
            await using var gate = await locks.AcquireAsync($"rider:{riderId}", LockTtl, LockWait, ct);
            if (gate is null) { await Release(key); return Result<Ride>.Fail(Outcome.Busy, "Server busy, try again"); }

            if (await uow.Rides.HasActiveRideForRiderAsync(riderId))
            { await Release(key); return Result<Ride>.Fail(Outcome.Conflict, "You already have an active ride"); }

            // Builder pattern: explicit step-by-step assembly of the ride from validated parts + server quote.
            var ride = new RideBuilder()
                .ForRider(riderId)
                .From(i.Pickup, i.PickupLat, i.PickupLng)
                .To(i.Drop, i.DropLat, i.DropLng)
                .WithVehicle(vehicle.Id)
                .WithPayment(i.Payment)
                .WithQuote(est.Value.DistanceKm, option.EtaMin, est.Value.Surge, option.Fare)
                .Build();
            uow.Rides.Add(ride);
            await uow.SaveChangesAsync(ct);
            await cache.InvalidateAsync(RideKeys.Available);
            if (key is not null) await idem.CompleteAsync(key, ride.Id.ToString());
            await notifier.NewRide(ride);
            return Result<Ride>.Success(ride);
        }
        catch { await Release(key); throw; }
    }

    private Task Release(string? key) => key is null ? Task.CompletedTask : idem.ReleaseAsync(key);
}
