using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// <summary>
/// Answers GetAvailableRidesQuery from the cache-aside Redis list (3s TTL, invalidated on writes),
/// filtered to the driver's vehicle class — a Bike driver isn't offered XL trips.
/// Single responsibility: this one hot read path.
/// </summary>
public class GetAvailableRidesQueryHandler(IUnitOfWork uow, IRideCache cache)
    : IRequestHandler<GetAvailableRidesQuery, List<AvailableRide>>
{
    public async Task<List<AvailableRide>> Handle(GetAvailableRidesQuery q, CancellationToken ct)
    {
        var all = await cache.GetOrCreateAsync(RideKeys.Available, TimeSpan.FromSeconds(3), () => uow.Rides.GetPendingAsync(50));
        return q.DriverVehicle is null ? all : all.Where(r => r.VehicleType == q.DriverVehicle).ToList();
    }
}
