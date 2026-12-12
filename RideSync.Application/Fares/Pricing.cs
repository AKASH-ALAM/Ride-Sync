using RideSync.Application.Interfaces.Fares;
namespace RideSync.Application.Fares;

/// <summary>
/// Static pricing/geo maths shared by the fare calculators and handlers: the vehicle catalog,
/// haversine road distance, duration estimates, the demand/supply surge multiplier, and a
/// convenience <see cref="Fare"/> that delegates to the Factory-created calculator (see FareFactory files).
/// Single responsibility: pure fare/geo calculation helpers — no state, no I/O. Currency: BDT (৳).
/// </summary>
public static class Pricing
{
    public static readonly IReadOnlyDictionary<string, VehicleType> Vehicles = new Dictionary<string, VehicleType>
    {
        ["bike"] = new("bike", "Bike", "🏍️", 1, 30, 12, 1, 26, "Beat the traffic"),
        ["car"]  = new("car",  "Car",  "🚗", 4, 50, 18, 2, 22, "Comfortable everyday rides"),
        ["xl"]   = new("xl",   "XL",   "🚙", 6, 80, 28, 3, 20, "Extra room for groups"),
    };

    private const double RoadFactor = 1.3;   // straight-line distance → realistic road distance

    public static double Haversine(double lat1, double lng1, double lat2, double lng2)
    {
        static double Rad(double d) => d * Math.PI / 180;
        var dLat = Rad(lat2 - lat1); var dLng = Rad(lng2 - lng1);
        var h = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) + Math.Cos(Rad(lat1)) * Math.Cos(Rad(lat2)) * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
        return 6371 * 2 * Math.Atan2(Math.Sqrt(h), Math.Sqrt(1 - h));
    }

    public static double RoadKm(double lat1, double lng1, double lat2, double lng2) => Math.Round(Haversine(lat1, lng1, lat2, lng2) * RoadFactor, 2);

    public static int DurationMin(VehicleType v, double km) => Math.Max(1, (int)Math.Ceiling(km / v.SpeedKmh * 60));

    /// Convenience delegate: resolves the vehicle's calculator through the factory (see FareCalculatorFactory).
    public static double Fare(VehicleType v, double km, double surge) =>
        FareCalculatorFactory.Instance.Create(v.Id).CalculateFare(km, surge);

    /// Demand/supply multiplier: 1.0 when drivers ≥ requests; rises 0.25 per extra request per driver, capped at 2.0×.
    public static double Surge(int pendingRequests, int onlineDrivers)
    {
        var ratio = (pendingRequests + 1.0) / Math.Max(1, onlineDrivers);
        return ratio <= 1 ? 1.0 : Math.Min(2.0, Math.Round(1 + 0.25 * (ratio - 1), 1));
    }
}
