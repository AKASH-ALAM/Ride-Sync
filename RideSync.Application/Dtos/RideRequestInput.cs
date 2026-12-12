using RideSync.Application.Fares;
using RideSync.Domain.Entities;
namespace RideSync.Application.Dtos;

/// Raw ride-request values as submitted by the rider UI. Single responsibility: carry the input
/// across the Application boundary (validation, fare recomputation happen in the handlers).
public record RideRequestInput(string Pickup, string Drop, double PickupLat, double PickupLng, double DropLat, double DropLng, string Vehicle, string Payment);
