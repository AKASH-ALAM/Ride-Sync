using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Wallet;

/// <summary>
/// Answers GetWalletQuery: balance + the 50 newest ledger rows.
/// Single responsibility: this one read (no mutations, no money movement).
/// </summary>
public class GetWalletQueryHandler(IUnitOfWork uow) : IRequestHandler<GetWalletQuery, WalletDetails>
{
    public async Task<WalletDetails> Handle(GetWalletQuery q, CancellationToken ct) =>
        new(await uow.Users.GetBalanceCentsAsync(q.UserId), await uow.Transactions.GetByUserAsync(q.UserId, 50));
}
