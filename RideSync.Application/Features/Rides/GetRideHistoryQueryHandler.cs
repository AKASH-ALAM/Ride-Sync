using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// <summary>
/// Answers GetRideHistoryQuery. Single responsibility: this one pass-through read.
/// </summary>
public class GetRideHistoryQueryHandler(IUnitOfWork uow) : IRequestHandler<GetRideHistoryQuery, List<Ride>>
{
    public Task<List<Ride>> Handle(GetRideHistoryQuery q, CancellationToken ct) => uow.Rides.GetHistoryAsync(q.UserId, q.Take);
}
