using RideSync.Application.Dtos;
using RideSync.Domain.Entities;
namespace RideSync.Application.Interfaces.Services;

/// Port: rate limiting (implemented as a Redis sliding window in Infrastructure).
/// Single responsibility: the check contract — one key, one limit, one window.
public interface IRateLimiter
{
    Task<RateLimitResult> CheckAsync(string key, int limit, TimeSpan window);
}
