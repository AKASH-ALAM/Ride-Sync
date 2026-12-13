using MediatR;
using RideSync.Application.Interfaces.Repositories;

namespace RideSync.Application.Features.Rides;

/// <summary>
/// Answers GetRideRiderForDriverQuery without loading navigation properties (hot path for live GPS relay).
/// Single responsibility: resolving the trip's rider id for an authorized driver.
/// </summary>
public class GetRideRiderForDriverQueryHandler(IUnitOfWork uow) : IRequestHandler<GetRideRiderForDriverQuery, Guid?>
{
    public Task<Guid?> Handle(GetRideRiderForDriverQuery q, CancellationToken ct) =>
        uow.Rides.GetRiderIdForDriverAsync(q.RideId, q.DriverId);
}
