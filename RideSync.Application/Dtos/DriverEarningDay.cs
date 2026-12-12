using RideSync.Application.Fares;
using RideSync.Domain.Entities;
namespace RideSync.Application.Dtos;

/// One row of the earnings report: per-day totals produced by the usp_GetDriverEarnings stored procedure.
/// Single responsibility: the report row shape (day, trip count, total fare).
public record DriverEarningDay(DateTime Day, int Trips, double TotalFare);
