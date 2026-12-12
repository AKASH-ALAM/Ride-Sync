using RideSync.Application.Common.Exceptions;
using RideSync.Application.Dtos;
using RideSync.Domain.Entities;
namespace RideSync.Application.Interfaces.Repositories;

/// <summary>
/// Unit of Work port (Clean Architecture: Application defines it, Infrastructure/EF Core implements it).
/// Single responsibility: the transaction boundary — one scoped unit of work exposes the repositories
/// and commits their tracked changes via a single SaveChanges (or an explicit transaction).
/// Infrastructure translates EF exceptions into <see cref="ConcurrencyConflictException"/> /
/// <see cref="DuplicateKeyException"/> so EF types never leak into the Application layer.
/// </summary>
public interface IUnitOfWork
{
    IUserRepository Users { get; }
    IRideRepository Rides { get; }
    IWalletTransactionRepository Transactions { get; }

    /// Commits every tracked change of this unit of work (one SaveChanges).
    Task<int> SaveChangesAsync(CancellationToken ct = default);

    /// Starts a DB transaction spanning several repository calls (e.g. "complete ride + pay driver" is ONE transaction).
    Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct = default);
}
