using RideSync.Application.Fares;
using RideSync.Domain.Entities;
namespace RideSync.Application.Dtos;

/// Pre-booking fare estimate: distance, ETA, current surge, nearby-driver count and per-class fares.
/// Single responsibility: carry the estimate result (produced by EstimateRideQueryHandler).
public record Estimate(double DistanceKm, int DurationMin, double Surge, int NearbyDrivers, List<FareOption> Options);
