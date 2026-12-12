using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// <summary>
/// Answers GetUnratedRideQuery. Single responsibility: this one pass-through read.
/// </summary>
public class GetUnratedRideQueryHandler(IUnitOfWork uow) : IRequestHandler<GetUnratedRideQuery, Ride?>
{
    public Task<Ride?> Handle(GetUnratedRideQuery q, CancellationToken ct) => uow.Rides.GetUnratedForRiderAsync(q.RiderId);
}
