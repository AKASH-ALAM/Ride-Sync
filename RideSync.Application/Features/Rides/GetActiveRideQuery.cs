using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// The user's single in-flight ride (query). Single responsibility: define this read request.
public record GetActiveRideQuery(Guid UserId) : IRequest<Ride?>;
