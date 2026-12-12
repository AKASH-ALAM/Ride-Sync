using RideSync.Application.Interfaces.Fares;
namespace RideSync.Application.Fares;

/// One priced option in a fare estimate (what the rider sees per vehicle class).
/// Single responsibility: carry the estimate result to the UI — computing it is the calculators' job.
public record FareOption(string Id, string Name, string Icon, int Seats, string Tagline, double Fare, int EtaMin);
