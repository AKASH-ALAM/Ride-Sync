using RideSync.Domain.Entities;
namespace RideSync.Application.Interfaces.Services;

/// <summary>
/// Port: cache-aside reads (implemented over Redis in Infrastructure).
/// Single responsibility: get-or-create + invalidate — callers never think about serialization or Redis errors
/// (the adapter falls through to the factory on miss/error).
/// </summary>
public interface IRideCache
{
    Task<T> GetOrCreateAsync<T>(string key, TimeSpan ttl, Func<Task<T>> factory);
    Task InvalidateAsync(string key);
}
