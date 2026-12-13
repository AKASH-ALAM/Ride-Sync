using RideSync.Application.Common.Exceptions;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using RideSync.Infrastructure.Data;

namespace RideSync.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF implementation of <see cref="IRideRepository"/>, including the stored-procedure earnings report
/// (SqlQueryRaw → usp_GetDriverEarnings) and the deliberately unsafe lab assign.
/// Single responsibility: ride persistence.
/// </summary>
public sealed class RideRepository(AppDb db) : IRideRepository
{
    private static readonly string[] RiderActive = [RideStatus.Pending, RideStatus.Accepted, RideStatus.DriverArrived, RideStatus.InProgress];
    private static readonly string[] DriverActive = [RideStatus.Accepted, RideStatus.DriverArrived, RideStatus.InProgress];

    public Task<Ride?> GetByIdAsync(Guid rideId, bool tracked = false) =>
        (tracked ? db.Rides : db.Rides.AsNoTracking()).FirstOrDefaultAsync(r => r.Id == rideId);

    public Task<Ride?> GetForUserAsync(Guid rideId, Guid userId) =>
        db.Rides.AsNoTracking().Include(r => r.Rider).Include(r => r.Driver)
            .FirstOrDefaultAsync(r => r.Id == rideId && (r.RiderId == userId || r.DriverId == userId));

    public Task<Ride?> GetActiveForUserAsync(Guid userId) =>
        db.Rides.AsNoTracking().Include(r => r.Rider).Include(r => r.Driver)
            .Where(r => (r.RiderId == userId || r.DriverId == userId) && RiderActive.Contains(r.Status))
            .OrderByDescending(r => r.RequestedAt).FirstOrDefaultAsync();

    public Task<Ride?> GetUnratedForRiderAsync(Guid riderId) =>
        db.Rides.AsNoTracking().Include(r => r.Driver)
            .Where(r => r.RiderId == riderId && r.Status == RideStatus.Completed && r.DriverRating == null)
            .OrderByDescending(r => r.CompletedAt).FirstOrDefaultAsync();

    public Task<List<Ride>> GetHistoryAsync(Guid userId, int take) =>
        db.Rides.AsNoTracking().Include(r => r.Rider).Include(r => r.Driver)
            .Where(r => r.RiderId == userId || r.DriverId == userId).OrderByDescending(r => r.RequestedAt).Take(take).ToListAsync();

    public Task<List<AvailableRide>> GetPendingAsync(int take = 50) =>
        db.Rides.AsNoTracking().Where(r => r.Status == RideStatus.Pending).OrderBy(r => r.RequestedAt).Take(take)
            .Select(r => new AvailableRide(r.Id, r.Rider!.Name, r.Rider.RatingCount == 0 ? null : (double)r.Rider.RatingSum / r.Rider.RatingCount,
                r.Pickup, r.Drop, r.DistanceKm, r.VehicleType, r.Fare, r.RequestedAt)).ToListAsync();

    public Task<int> CountPendingAsync() => db.Rides.CountAsync(r => r.Status == RideStatus.Pending);

    public Task<bool> HasActiveRideForRiderAsync(Guid riderId) =>
        db.Rides.AnyAsync(r => r.RiderId == riderId && RiderActive.Contains(r.Status));

    public Task<bool> HasActiveRideForDriverAsync(Guid driverId) =>
        db.Rides.AnyAsync(r => r.DriverId == driverId && DriverActive.Contains(r.Status));

    public void Add(Ride ride) => db.Rides.Add(ride);

    public Task<int> TryRateAtomicAsync(Guid rideId, Guid riderId, int stars) =>
        db.Rides.Where(r => r.Id == rideId && r.RiderId == riderId && r.Status == RideStatus.Completed && r.DriverRating == null)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.DriverRating, stars));

    public Task<Guid?> GetDriverIdAsync(Guid rideId) =>
        db.Rides.Where(r => r.Id == rideId).Select(r => r.DriverId).FirstAsync();

    public Task<Guid?> GetRiderIdForDriverAsync(Guid rideId, Guid driverId) =>
        db.Rides.AsNoTracking().Where(r => r.Id == rideId && r.DriverId == driverId)
            .Select(r => (Guid?)r.RiderId).FirstOrDefaultAsync();

    public async Task UnsafeAssignAsync(Guid rideId, Guid driverId) =>
        await db.Rides.Where(r => r.Id == rideId).ExecuteUpdateAsync(s => s
            .SetProperty(r => r.DriverId, driverId).SetProperty(r => r.Status, RideStatus.Accepted));

    public async Task<List<DriverEarningDay>> GetDriverEarningsAsync(Guid driverId, DateTime fromInclusive, DateTime toExclusive) =>
        await db.Database.SqlQueryRaw<DriverEarningDay>(
            "EXEC usp_GetDriverEarnings @DriverId = {0}, @FromInclusive = {1}, @ToExclusive = {2}",
            driverId, fromInclusive, toExclusive).ToListAsync();
}
