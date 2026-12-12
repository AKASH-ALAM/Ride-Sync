using RideSync.Application.Interfaces.Fares;
namespace RideSync.Application.Fares;

/// Fare calculator for the Bike class. Single responsibility: Bike fares (rates come from its VehicleType).
public sealed class BikeFareCalculator(VehicleType vehicle) : VehicleFareCalculator(vehicle);
