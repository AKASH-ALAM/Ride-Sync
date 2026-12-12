using RideSync.Application.Interfaces.Fares;
namespace RideSync.Application.Fares;

/// One vehicle class's commercial terms (rates + speed). Single responsibility: the rate data itself —
/// fare maths lives in the calculators (VehicleFareCalculator), this record only describes a class.
public record VehicleType(string Id, string Name, string Icon, int Seats, double Base, double PerKm, double PerMin, double SpeedKmh, string Tagline);
