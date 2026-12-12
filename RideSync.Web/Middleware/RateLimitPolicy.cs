namespace RideSync.Web.Middleware;

/// Configuration shape of one named rate-limit policy (appsettings.json → RateLimits).
/// Single responsibility: bind the policy settings (limit + window) — no enforcement logic.
public class RateLimitPolicy { public int Limit { get; set; } = 100; public int WindowSeconds { get; set; } = 60; }
