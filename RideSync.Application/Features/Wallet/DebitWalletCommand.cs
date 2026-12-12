using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Wallet;

/// Debit money from a wallet (command). Single responsibility: define the debit request —
/// the atomic insufficient-funds guard lives in DebitWalletCommandHandler.
public record DebitWalletCommand(Guid UserId, long Cents, string Description, Guid? RideId = null) : IRequest<long?>;
