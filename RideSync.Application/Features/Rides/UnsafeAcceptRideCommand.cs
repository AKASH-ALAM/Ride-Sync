using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// The deliberately buggy accept (command) — exists only for the Race Lab demo.
/// Single responsibility: define the unsafe request; the race itself is in UnsafeAcceptRideCommandHandler.
public record UnsafeAcceptRideCommand(Guid RideId, Guid DriverId) : IRequest<Result<Ride>>;
