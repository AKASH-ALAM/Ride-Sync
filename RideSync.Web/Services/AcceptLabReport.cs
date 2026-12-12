namespace RideSync.Web.Services;

/// Race Lab result for the accept experiment. Single responsibility: carry the numbers
/// (how many of N simultaneous drivers were told they won) from LabService to the Lab view.
public record AcceptLabReport(int Drivers, int Winners, int Rejected, int Busy, long Ms, Guid? FinalDriver);
