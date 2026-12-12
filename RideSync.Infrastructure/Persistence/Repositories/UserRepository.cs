using RideSync.Application.Common.Exceptions;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using RideSync.Infrastructure.Data;

namespace RideSync.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF implementation of <see cref="IUserRepository"/>. The race-critical operations stay as single
/// ExecuteUpdateAsync statements here — the DB, not C#, decides the winner.
/// Single responsibility: user persistence (reads, atomic debit/credit, rating bump).
/// </summary>
public sealed class UserRepository(AppDb db) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, bool tracked = false) =>
        (tracked ? db.Users : db.Users.AsNoTracking()).FirstOrDefaultAsync(u => u.Id == id);

    public Task<User?> GetByEmailAsync(string email) =>
        db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);

    public Task<long> GetBalanceCentsAsync(Guid userId) =>
        db.Users.Where(u => u.Id == userId).Select(u => u.BalanceCents).FirstAsync();

    public Task<string?> GetVehicleTypeAsync(Guid driverId) =>
        db.Users.Where(u => u.Id == driverId).Select(u => u.VehicleType).FirstOrDefaultAsync();

    public void Add(User user) => db.Users.Add(user);

    public async Task<bool> TryDebitAtomicAsync(Guid userId, long cents)
    {
        var rows = await db.Users.Where(u => u.Id == userId && u.BalanceCents >= cents)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.BalanceCents, u => u.BalanceCents - cents));
        return rows > 0;
    }

    public async Task CreditAtomicAsync(Guid userId, long cents) =>
        await db.Users.Where(u => u.Id == userId)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.BalanceCents, u => u.BalanceCents + cents));

    public async Task BumpRatingAsync(Guid driverId, int stars) =>
        await db.Users.Where(u => u.Id == driverId).ExecuteUpdateAsync(s => s
            .SetProperty(u => u.RatingSum, u => u.RatingSum + stars)
            .SetProperty(u => u.RatingCount, u => u.RatingCount + 1));
}
