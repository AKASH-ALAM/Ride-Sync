using RideSync.Application.Interfaces.Fares;
namespace RideSync.Application.Fares;

/// <summary>
/// Shared fare formula (template method) for all vehicle calculators:
/// fare = max(minimum, (base + perKm·km + perMin·min) × surge), rounded to whole taka.
/// Single responsibility: the common formula — per-class calculators only bind it to their VehicleType.
/// </summary>
public abstract class VehicleFareCalculator(VehicleType vehicle) : IFareCalculator
{
    private const double MinFare = 40;

    public VehicleType Vehicle => vehicle;

    public int EtaMinutes(double km) => Pricing.DurationMin(vehicle, km);

    public double CalculateFare(double km, double surge) =>
        Math.Round(Math.Max(MinFare, (vehicle.Base + vehicle.PerKm * km + vehicle.PerMin * EtaMinutes(km)) * surge), 0);
}
