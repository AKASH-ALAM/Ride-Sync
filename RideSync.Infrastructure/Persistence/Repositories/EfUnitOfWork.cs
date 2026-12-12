using RideSync.Application.Common.Exceptions;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RideSync.Infrastructure.Data;

namespace RideSync.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of the Unit of Work port. All repositories of one scope share the SAME
/// scoped <see cref="AppDb"/> instance (= one unit of work): changes accumulate in the change tracker
/// and commit via a single SaveChanges / explicit transaction.
/// Single responsibility: the transaction boundary + translating EF exceptions into Application exceptions.
/// </summary>
public sealed class EfUnitOfWork(AppDb db) : IUnitOfWork
{
    public IUserRepository Users { get; } = new UserRepository(db);
    public IRideRepository Rides { get; } = new RideRepository(db);
    public IWalletTransactionRepository Transactions { get; } = new WalletTransactionRepository(db);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try { return await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException ex)
        {
            // rowversion check matched 0 rows: another writer won. Surface it without leaking EF types upward.
            throw new ConcurrencyConflictException("The record was changed by another request; retry.", ex);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            throw new DuplicateKeyException("A record with the same unique value already exists.", ex);
        }
    }

    private static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException is SqlException { Number: 2627 or 2601 };   // 2627 = PK/unique violation, 2601 = unique index

    public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct = default) =>
        new EfUnitOfWorkTransaction(await db.Database.BeginTransactionAsync(ct));
}
