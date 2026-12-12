using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// <summary>
/// Answers GetDriverEarningsQuery via the repository's stored-procedure call
/// (one row per day: trips + total fare). Single responsibility: this one report read —
/// the aggregation itself lives in SQL (usp_GetDriverEarnings), not in C#.
/// </summary>
public class GetDriverEarningsQueryHandler(IUnitOfWork uow) : IRequestHandler<GetDriverEarningsQuery, List<DriverEarningDay>>
{
    public Task<List<DriverEarningDay>> Handle(GetDriverEarningsQuery q, CancellationToken ct) =>
        q.ToExclusive <= q.FromInclusive
            ? Task.FromResult<List<DriverEarningDay>>([])
            : uow.Rides.GetDriverEarningsAsync(q.DriverId, q.FromInclusive, q.ToExclusive);
}
