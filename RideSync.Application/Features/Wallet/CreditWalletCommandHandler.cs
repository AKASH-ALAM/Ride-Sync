using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Wallet;

/// <summary>
/// Credits a wallet: ONE atomic balance UPDATE + its ledger row, committed together.
/// Single responsibility: this one use case (wallet credit) — debit/reads have their own handlers.
/// </summary>
public class CreditWalletCommandHandler(IUnitOfWork uow) : IRequestHandler<CreditWalletCommand, long>
{
    public async Task<long> Handle(CreditWalletCommand cmd, CancellationToken ct)
    {
        await using var tx = await uow.BeginTransactionAsync(ct);
        await uow.Users.CreditAtomicAsync(cmd.UserId, cmd.Cents);
        uow.Transactions.Add(new WalletTransaction { UserId = cmd.UserId, RideId = cmd.RideId, Type = "credit", AmountCents = cmd.Cents, Description = cmd.Description });
        await uow.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return await uow.Users.GetBalanceCentsAsync(cmd.UserId);
    }
}
