using RideSync.Application.Interfaces.Fares;
namespace RideSync.Application.Fares;

/// Fare calculator for the Car class. Single responsibility: Car fares (rates come from its VehicleType).
public sealed class CarFareCalculator(VehicleType vehicle) : VehicleFareCalculator(vehicle);
