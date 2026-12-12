using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// Driver earnings for a date range (query) — answered by the usp_GetDriverEarnings stored procedure.
/// Single responsibility: define the report request (driver + [from, to) range).
public record GetDriverEarningsQuery(Guid DriverId, DateTime FromInclusive, DateTime ToExclusive) : IRequest<List<DriverEarningDay>>;
