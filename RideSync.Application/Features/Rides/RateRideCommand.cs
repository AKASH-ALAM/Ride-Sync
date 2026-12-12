using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// Submit a 1–5 driver rating (command). Single responsibility: define the rating request —
/// the rate-exactly-once atomic guard lives in RateRideCommandHandler.
public record RateRideCommand(Guid RideId, Guid RiderId, int Stars) : IRequest<Result<int>>;
