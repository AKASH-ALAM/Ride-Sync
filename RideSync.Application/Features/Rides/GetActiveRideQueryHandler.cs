using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// <summary>
/// Answers GetActiveRideQuery. Single responsibility: this one pass-through read
/// (the panel then decides which screen to show based on the ride's status).
/// </summary>
public class GetActiveRideQueryHandler(IUnitOfWork uow) : IRequestHandler<GetActiveRideQuery, Ride?>
{
    public Task<Ride?> Handle(GetActiveRideQuery q, CancellationToken ct) => uow.Rides.GetActiveForUserAsync(q.UserId);
}
