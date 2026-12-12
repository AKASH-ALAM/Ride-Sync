using RideSync.Application.Fares;
using RideSync.Domain.Entities;
namespace RideSync.Application.Dtos;

/// One pending ride as shown in a driver's request list (projection — no navigation objects).
/// Single responsibility: the drivers' hot-list row shape.
public record AvailableRide(Guid Id, string RiderName, double? RiderRating, string Pickup, string Drop, double DistanceKm, string VehicleType, double Fare, DateTime RequestedAt);
