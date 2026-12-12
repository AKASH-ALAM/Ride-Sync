using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// <summary>
/// Answers GetRideForUserQuery. Single responsibility: this one pass-through read
/// (returns null for rides the user doesn't own — the controller turns that into a 404).
/// </summary>
public class GetRideForUserQueryHandler(IUnitOfWork uow) : IRequestHandler<GetRideForUserQuery, Ride?>
{
    public Task<Ride?> Handle(GetRideForUserQuery q, CancellationToken ct) => uow.Rides.GetForUserAsync(q.RideId, q.UserId);
}
