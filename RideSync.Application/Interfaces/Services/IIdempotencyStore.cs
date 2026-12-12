using RideSync.Domain.Entities;
namespace RideSync.Application.Interfaces.Services;

/// <summary>
/// Port: idempotency keys (implemented over Redis SET NX in Infrastructure).
/// Single responsibility: claim/complete/release of one-shot keys, so a retried request
/// returns the first result instead of executing twice.
/// </summary>
public interface IIdempotencyStore
{
    /// Returns (true, null) if this caller owns the key; (false, value) if somebody already claimed it.
    Task<(bool Claimed, string? Existing)> TryClaimAsync(string key);
    Task CompleteAsync(string key, string value);
    Task ReleaseAsync(string key);
}
