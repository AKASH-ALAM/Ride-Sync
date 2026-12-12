using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Wallet;

/// Credit money into a wallet (command). Single responsibility: define the credit request —
/// the atomic balance change + ledger row live in CreditWalletCommandHandler.
public record CreditWalletCommand(Guid UserId, long Cents, string Description, Guid? RideId = null) : IRequest<long>;
