using RideSync.Domain.Entities;

namespace RideSync.Application;

/// <summary>
/// Builder pattern for ride creation (CV claim): assembling a Ride needs rider, route, vehicle,
/// payment and a server-computed quote — an 11-field object initializer scattered/typo-prone.
/// The fluent builder makes each step explicit and validates the essential parts in <see cref="Build"/>.
/// Used by RequestRideCommandHandler; fare/surge/distance always come from the server-side estimate.
/// </summary>
public sealed class RideBuilder
{
    private readonly Ride _ride = new();
    private bool _hasRider, _hasRoute, _hasVehicle, _hasPayment, _hasQuote;

    public RideBuilder ForRider(Guid riderId)
    {
        _ride.RiderId = riderId;
        _hasRider = riderId != Guid.Empty;
        return this;
    }

    public RideBuilder From(string pickup, double lat, double lng)
    {
        _ride.Pickup = pickup?.Trim() ?? "";
        _ride.PickupLat = lat;
        _ride.PickupLng = lng;
        return this;
    }

    public RideBuilder To(string drop, double lat, double lng)
    {
        _ride.Drop = drop?.Trim() ?? "";
        _ride.DropLat = lat;
        _ride.DropLng = lng;
        _hasRoute = !string.IsNullOrWhiteSpace(_ride.Pickup) && !string.IsNullOrWhiteSpace(_ride.Drop);
        return this;
    }

    public RideBuilder WithVehicle(string vehicleType)
    {
        _ride.VehicleType = vehicleType;
        _hasVehicle = !string.IsNullOrWhiteSpace(vehicleType);
        return this;
    }

    public RideBuilder WithPayment(string paymentMethod)
    {
        _ride.PaymentMethod = paymentMethod;
        _hasPayment = paymentMethod is "cash" or "wallet";
        return this;
    }

    /// The server-computed quote (distance/duration/surge/fare) from the fare estimate — never client-supplied.
    public RideBuilder WithQuote(double distanceKm, int durationMin, double surge, double fare)
    {
        _ride.DistanceKm = distanceKm;
        _ride.DurationMin = durationMin;
        _ride.Surge = surge;
        _ride.Fare = fare;
        _hasQuote = fare > 0 && distanceKm > 0;
        return this;
    }

    public Ride Build()
    {
        if (!_hasRider) throw new InvalidOperationException("RideBuilder: rider is required (call ForRider).");
        if (!_hasRoute) throw new InvalidOperationException("RideBuilder: pickup and drop are required (call From/To).");
        if (!_hasVehicle) throw new InvalidOperationException("RideBuilder: vehicle type is required (call WithVehicle).");
        if (!_hasPayment) throw new InvalidOperationException("RideBuilder: payment method must be 'cash' or 'wallet' (call WithPayment).");
        if (!_hasQuote) throw new InvalidOperationException("RideBuilder: a positive server quote is required (call WithQuote).");
        return _ride;
    }
}
