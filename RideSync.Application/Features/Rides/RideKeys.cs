using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
namespace RideSync.Application.Features.Rides;

/// <summary>
/// Well-known Redis keys for rides. Single responsibility: name the keys in one place
/// (the available-rides cache key must agree between the writer handlers and the cache-aside reader).
/// </summary>
public static class RideKeys
{
    /// Cache key for the drivers' hot "available rides" list (cache-aside: read-through + invalidate on writes).
    public const string Available = "rides:available";
}
