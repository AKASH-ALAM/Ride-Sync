using RideSync.Application.Interfaces.Fares;
namespace RideSync.Application.Fares;

/// <summary>
/// The factory: maps each catalog VehicleType to its concrete calculator.
/// Single responsibility: owning the id → calculator registry (built once from Pricing.Vehicles).
/// Calculators are stateless, so the shared <see cref="Instance"/> serves every request.
/// </summary>
public sealed class FareCalculatorFactory : IFareCalculatorFactory
{
    public static readonly FareCalculatorFactory Instance = new();

    private readonly Dictionary<string, IFareCalculator> _byId;

    public FareCalculatorFactory()
    {
        _byId = Pricing.Vehicles.Values.ToDictionary(v => v.Id, CreateFor);
    }

    private static IFareCalculator CreateFor(VehicleType v) => v.Id switch
    {
        "bike" => new BikeFareCalculator(v),
        "car" => new CarFareCalculator(v),
        "xl" => new XlFareCalculator(v),
        _ => throw new ArgumentException($"No fare calculator for vehicle '{v.Id}'", nameof(v)),
    };

    public IFareCalculator Create(string vehicleId) =>
        _byId.TryGetValue(vehicleId ?? "", out var calc)
            ? calc
            : throw new ArgumentException($"Unknown vehicle type '{vehicleId}'", nameof(vehicleId));

    public IReadOnlyCollection<IFareCalculator> All => _byId.Values;
}
