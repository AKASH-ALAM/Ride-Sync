namespace RideSync.Domain.Entities;

/// Ride lifecycle states. Single responsibility: the status vocabulary + which states count as "in flight".
public static class RideStatus
{
    public const string Pending = "pending", Accepted = "accepted", DriverArrived = "driver_arrived",
        InProgress = "in_progress", Completed = "completed", Cancelled = "cancelled";
    public static bool IsActive(string s) => s is Pending or Accepted or DriverArrived or InProgress;
}
