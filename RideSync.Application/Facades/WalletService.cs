using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Features.Rides;
using RideSync.Application.Features.Users;
using RideSync.Application.Features.Wallet;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Facades;

/// <summary>
/// Back-compat facade for the wallet: dispatches Credit/DebitWalletCommand through MediatR.
/// Single responsibility: the service-shaped wallet API for the Race Lab/tests — logic in Features/Wallet handlers.
/// </summary>
public class WalletService(ISender sender)
{
    /// Returns the new balance, or null if funds are insufficient.
    public Task<long?> DebitAsync(Guid userId, long cents, string description, Guid? rideId = null) =>
        sender.Send(new DebitWalletCommand(userId, cents, description, rideId));

    public Task<long> CreditAsync(Guid userId, long cents, string description, Guid? rideId = null) =>
        sender.Send(new CreditWalletCommand(userId, cents, description, rideId));
}
