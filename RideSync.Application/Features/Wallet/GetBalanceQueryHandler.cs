using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Wallet;

/// <summary>
/// Answers GetBalanceQuery with the raw balance (cents). Single responsibility: this one read —
/// used by the rider panel, which only needs the number for display.
/// </summary>
public class GetBalanceQueryHandler(IUnitOfWork uow) : IRequestHandler<GetBalanceQuery, long>
{
    public Task<long> Handle(GetBalanceQuery q, CancellationToken ct) => uow.Users.GetBalanceCentsAsync(q.UserId);
}
