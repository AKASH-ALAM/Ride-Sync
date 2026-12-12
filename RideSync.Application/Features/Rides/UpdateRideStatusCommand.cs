using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// Advance/cancel a ride's status (command). Single responsibility: define the transition request —
/// allowed-transition rules and the completion payout transaction live in the handler.
public record UpdateRideStatusCommand(Guid RideId, Guid UserId, string NewStatus) : IRequest<Result<Ride>>;
