using RideSync.Application.Fares;
namespace RideSync.Application.Interfaces.Fares;

/// <summary>
/// Factory abstraction: creates the right <see cref="IFareCalculator"/> for a vehicle id.
/// Single responsibility: calculator creation/lookup — callers never switch on "bike"/"car"/"xl" themselves,
/// and a new class is one new calculator + one registry entry in <see cref="FareCalculatorFactory"/>.
/// </summary>
public interface IFareCalculatorFactory
{
    /// Calculator for a vehicle id ("bike" | "car" | "xl"). Throws ArgumentException for unknown ids.
    IFareCalculator Create(string vehicleId);

    /// One calculator per supported vehicle class (for fare estimates showing all options).
    IReadOnlyCollection<IFareCalculator> All { get; }
}
