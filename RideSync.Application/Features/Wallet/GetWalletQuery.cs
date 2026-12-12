using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Wallet;

/// Load a wallet overview (query). Single responsibility: define the read request —
/// balance + recent ledger rows are fetched by GetWalletQueryHandler.
public record GetWalletQuery(Guid UserId) : IRequest<WalletDetails>;
