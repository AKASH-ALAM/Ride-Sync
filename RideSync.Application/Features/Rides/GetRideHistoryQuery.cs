using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// A user's ride history, newest first (query). Single responsibility: define this read request.
public record GetRideHistoryQuery(Guid UserId, int Take = 50) : IRequest<List<Ride>>;
