using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// Request a ride (command). Single responsibility: define the booking request (rider + input +
/// idempotency key) — the double-booking/idempotency/lock orchestration lives in the handler.
public record RequestRideCommand(Guid RiderId, RideRequestInput Input, string? IdempotencyKey) : IRequest<Result<Ride>>;
