using RideSync.Application.Interfaces.Fares;
namespace RideSync.Application.Fares;

/// Fare calculator for the XL class. Single responsibility: XL fares (rates come from its VehicleType).
public sealed class XlFareCalculator(VehicleType vehicle) : VehicleFareCalculator(vehicle);
