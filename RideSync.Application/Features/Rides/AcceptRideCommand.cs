using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// Accept a pending ride as a driver (command). Single responsibility: define the accept request —
/// the two-driver race protection lives in AcceptRideCommandHandler.
public record AcceptRideCommand(Guid RideId, Guid DriverId) : IRequest<Result<Ride>>;
