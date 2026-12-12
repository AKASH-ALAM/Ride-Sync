using RideSync.Application.Common.Exceptions;
using RideSync.Application.Dtos;
using RideSync.Domain.Entities;
namespace RideSync.Application.Interfaces.Repositories;

/// <summary>
/// Wallet ledger persistence port. Single responsibility: ledger rows only —
/// balance changes themselves are atomic UPDATEs in <see cref="IUserRepository"/>; this records their audit trail.
/// </summary>
public interface IWalletTransactionRepository
{
    void Add(WalletTransaction transaction);
    Task<List<WalletTransaction>> GetByUserAsync(Guid userId, int take);
}
