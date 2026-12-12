using RideSync.Domain.Entities;

namespace RideSync.Web.Models.ViewModels;

/// Rider map panel model. Single responsibility: everything the _RiderPanel partial needs in one shape —
/// active ride, unrated ride (rating card), wallet balance, and the per-form idempotency key.
public class RiderPanelVm
{
    public Ride? Active { get; set; }
    public Ride? Unrated { get; set; }
    public double Balance { get; set; }
    public string IdempotencyKey { get; set; } = Guid.NewGuid().ToString("N"); // one per rendered booking form
}
