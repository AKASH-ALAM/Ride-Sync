using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Wallet;

/// <summary>
/// Debits a wallet with the double-spend guard: the atomic UPDATE ... WHERE Balance >= @amt matches
/// 0 rows when funds are insufficient, and then no ledger row is written (returns null).
/// Single responsibility: this one use case (wallet debit).
/// </summary>
public class DebitWalletCommandHandler(IUnitOfWork uow) : IRequestHandler<DebitWalletCommand, long?>
{
    /// Returns the new balance, or null if funds are insufficient (atomic UPDATE matched 0 rows).
    public async Task<long?> Handle(DebitWalletCommand cmd, CancellationToken ct)
    {
        await using var tx = await uow.BeginTransactionAsync(ct);
        if (!await uow.Users.TryDebitAtomicAsync(cmd.UserId, cmd.Cents)) return null;   // tx disposed → rollback, nothing written
        uow.Transactions.Add(new WalletTransaction { UserId = cmd.UserId, RideId = cmd.RideId, Type = "debit", AmountCents = cmd.Cents, Description = cmd.Description });
        await uow.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return await uow.Users.GetBalanceCentsAsync(cmd.UserId);
    }
}
