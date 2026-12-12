using RideSync.Application.Common.Exceptions;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using RideSync.Infrastructure.Data;

namespace RideSync.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF implementation of <see cref="IWalletTransactionRepository"/>.
/// Single responsibility: wallet ledger rows (append + read history) — balances live in UserRepository.
/// </summary>
public sealed class WalletTransactionRepository(AppDb db) : IWalletTransactionRepository
{
    public void Add(WalletTransaction transaction) => db.Transactions.Add(transaction);

    public Task<List<WalletTransaction>> GetByUserAsync(Guid userId, int take) =>
        db.Transactions.AsNoTracking().Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt).Take(take).ToListAsync();
}
