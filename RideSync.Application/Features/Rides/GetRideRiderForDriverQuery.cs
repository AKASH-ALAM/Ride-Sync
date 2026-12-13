using MediatR;

namespace RideSync.Application.Features.Rides;

/// Resolves the rider of an active ride owned by the given driver (used for live GPS relay).
public record GetRideRiderForDriverQuery(Guid RideId, Guid DriverId) : IRequest<Guid?>;
