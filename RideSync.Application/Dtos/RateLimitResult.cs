using RideSync.Application.Dtos;
using RideSync.Domain.Entities;
namespace RideSync.Application.Dtos;

/// Outcome of one rate-limit check. Single responsibility: carry the verdict (allowed? remaining? retry-after?)
/// from the limiter port to the middleware.
public record RateLimitResult(bool Allowed, int Limit, int Remaining, TimeSpan RetryAfter);
