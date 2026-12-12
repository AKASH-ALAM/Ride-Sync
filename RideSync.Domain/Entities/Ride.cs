using System.ComponentModel.DataAnnotations;

namespace RideSync.Domain.Entities;

/// One ride from request to completion. Single responsibility: ride data (route, quote, parties, status, rating).
/// Creation is assembled by RideBuilder (Application); transitions live in UpdateRideStatusCommandHandler.
public class Ride
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RiderId { get; set; }
    public Guid? DriverId { get; set; }
    public User? Rider { get; set; }
    public User? Driver { get; set; }

    public string Pickup { get; set; } = "";
    public string Drop { get; set; } = "";
    public double PickupLat { get; set; }
    public double PickupLng { get; set; }
    public double DropLat { get; set; }
    public double DropLng { get; set; }
    public double DistanceKm { get; set; }
    public int DurationMin { get; set; }
    [MaxLength(10)] public string VehicleType { get; set; } = "car";
    [MaxLength(10)] public string PaymentMethod { get; set; } = "cash";   // cash | wallet
    public double Surge { get; set; } = 1.0;
    public double Fare { get; set; }
    public int? DriverRating { get; set; }                                 // 1-5, set once by the rider
    [MaxLength(20)] public string Status { get; set; } = RideStatus.Pending;
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public DateTime? AcceptedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    [Timestamp] public byte[] RowVersion { get; set; } = [];
}
