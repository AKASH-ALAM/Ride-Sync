using RideSync.Application.Common.Exceptions;
using RideSync.Application.Dtos;
using RideSync.Domain.Entities;
namespace RideSync.Application.Interfaces.Repositories;

/// <summary>
/// Ride persistence port. Single responsibility: ride data access — reads for rider/driver views,
/// the pending-rides projection, and the race-critical atomic try-rate / unsafe-lab operations.
/// The earnings report delegates to the usp_GetDriverEarnings stored procedure (Infrastructure/Sql).
/// </summary>
public interface IRideRepository
{
    Task<Ride?> GetByIdAsync(Guid rideId, bool tracked = false);
    Task<Ride?> GetForUserAsync(Guid rideId, Guid userId);

    /// The user's single in-flight ride (pending/accepted/arrived/in-progress), newest first.
    Task<Ride?> GetActiveForUserAsync(Guid userId);

    /// Most recent completed-but-unrated ride of this rider (drives the "Rate your driver" card).
    Task<Ride?> GetUnratedForRiderAsync(Guid riderId);

    Task<List<Ride>> GetHistoryAsync(Guid userId, int take);

    /// Pending rides projected for the drivers' hot list (cached cache-aside by the query handler).
    Task<List<AvailableRide>> GetPendingAsync(int take = 50);

    Task<int> CountPendingAsync();
    Task<bool> HasActiveRideForRiderAsync(Guid riderId);
    Task<bool> HasActiveRideForDriverAsync(Guid driverId);

    void Add(Ride ride);

    /// ONE atomic UPDATE ... SET DriverRating = @stars WHERE ... AND DriverRating IS NULL.
    /// Returns affected rows: 1 = caller won the "rate exactly once" race, 0 = already rated / not yours / not completed.
    Task<int> TryRateAtomicAsync(Guid rideId, Guid riderId, int stars);

    Task<Guid?> GetDriverIdAsync(Guid rideId);
    Task<Guid?> GetRiderIdForDriverAsync(Guid rideId, Guid driverId);

    /// DELIBERATELY BUGGY blind assign (no lock, no WHERE status='pending') — exists only for the Race Lab demo.
    Task UnsafeAssignAsync(Guid rideId, Guid driverId);

    /// Driver earnings grouped by day, computed by the usp_GetDriverEarnings stored procedure (see Infrastructure/Sql).
    Task<List<DriverEarningDay>> GetDriverEarningsAsync(Guid driverId, DateTime fromInclusive, DateTime toExclusive);
}
