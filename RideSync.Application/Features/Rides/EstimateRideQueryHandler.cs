using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Interfaces.Fares;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// <summary>
/// Answers EstimateRideQuery: validates coordinates, measures road distance, derives surge from
/// pending-vs-online counts, and prices every vehicle class through the fare Factory.
/// Single responsibility: fare estimation only (no ride is created here).
/// </summary>
public class EstimateRideQueryHandler(IUnitOfWork uow, IDriverPresence presence, IFareCalculatorFactory fares)
    : IRequestHandler<EstimateRideQuery, Result<Estimate>>
{
    private static bool ValidCoords(double lat, double lng) => lat is >= -90 and <= 90 && lng is >= -180 and <= 180 && (lat != 0 || lng != 0);

    public async Task<Result<Estimate>> Handle(EstimateRideQuery q, CancellationToken ct)
    {
        if (!ValidCoords(q.Plat, q.Plng) || !ValidCoords(q.Dlat, q.Dlng)) return Result<Estimate>.Fail(Outcome.Invalid, "Invalid coordinates");
        var km = Pricing.RoadKm(q.Plat, q.Plng, q.Dlat, q.Dlng);
        if (km < 0.2) return Result<Estimate>.Fail(Outcome.Invalid, "Pickup and drop are too close");
        if (km > 150) return Result<Estimate>.Fail(Outcome.Invalid, "Trips over 150 km are not supported");

        var online = await presence.OnlineCountAsync();
        var pending = await uow.Rides.CountPendingAsync();
        var surge = Pricing.Surge(pending, online);
        var nearby = (await presence.NearbyAsync(q.Plat, q.Plng, 5)).Count;

        // Factory pattern: one calculator per vehicle class prices its own option.
        var options = fares.All.Select(calc => new FareOption(calc.Vehicle.Id, calc.Vehicle.Name, calc.Vehicle.Icon, calc.Vehicle.Seats, calc.Vehicle.Tagline,
            calc.CalculateFare(km, surge), calc.EtaMinutes(km))).ToList();
        return Result<Estimate>.Success(new Estimate(km, fares.Create("car").EtaMinutes(km), surge, nearby, options));
    }
}
