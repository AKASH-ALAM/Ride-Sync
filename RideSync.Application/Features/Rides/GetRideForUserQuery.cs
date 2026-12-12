using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// One ride visible to a specific user (query, receipt page) — ownership enforced in the repository filter.
/// Single responsibility: define this read request.
public record GetRideForUserQuery(Guid RideId, Guid UserId) : IRequest<Ride?>;
