namespace RideSync.Web.Middleware;

/// <summary>
/// Put on a controller/action to pick a named rate-limit policy (see "RateLimits" in appsettings.json).
/// Single responsibility: declare which policy applies — enforcing it is RateLimitMiddleware's job.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RateLimitAttribute(string policy) : Attribute { public string Policy { get; } = policy; }
