using RideSync.Domain.Entities;
namespace RideSync.Application.Interfaces.Services;

/// Port: distributed locking (implemented over Redis in Infrastructure).
/// Single responsibility: the locking contract — acquire/release semantics, nothing about Redis itself.
public interface IDistributedLock
{
    /// Tries to acquire the lock, retrying until <paramref name="wait"/> elapses. Returns null on timeout.
    Task<IAsyncDisposable?> AcquireAsync(string resource, TimeSpan ttl, TimeSpan wait, CancellationToken ct = default);
}
