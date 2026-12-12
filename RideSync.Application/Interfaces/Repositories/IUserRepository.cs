using RideSync.Application.Common.Exceptions;
using RideSync.Application.Dtos;
using RideSync.Domain.Entities;

namespace RideSync.Application.Interfaces.Repositories;

/// <summary>
/// User persistence port. Single responsibility: user data access — including the race-critical atomic
/// balance/rating UPDATEs (the DB, not C#, decides the winner). Handlers depend only on this interface.
/// </summary>
public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, bool tracked = false);
    Task<User?> GetByEmailAsync(string email);

    /// Balance in cents. Throws if the user does not exist (callers only ask for known, logged-in users).
    Task<long> GetBalanceCentsAsync(Guid userId);
    Task<string?> GetVehicleTypeAsync(Guid driverId);

    void Add(User user);

    /// ONE atomic UPDATE ... SET Balance = Balance - @amt WHERE Id = @id AND Balance >= @amt.
    /// Returns false (0 rows) when funds are insufficient — this is what makes double-spend impossible.
    Task<bool> TryDebitAtomicAsync(Guid userId, long cents);

    /// ONE atomic UPDATE ... SET Balance = Balance + @amt WHERE Id = @id.
    Task CreditAtomicAsync(Guid userId, long cents);

    /// ONE atomic UPDATE bumping the driver's rating aggregate (sum + count). Only call after a successful TryRate.
    Task BumpRatingAsync(Guid driverId, int stars);
}
