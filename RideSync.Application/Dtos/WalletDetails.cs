using RideSync.Application.Fares;
using RideSync.Domain.Entities;
namespace RideSync.Application.Dtos;

/// Wallet overview returned by GetWalletQuery. Single responsibility: carry balance + ledger rows
/// (the Web layer maps it into WalletVm; keeping it transport-free preserves the layering).
public record WalletDetails(long BalanceCents, List<WalletTransaction> Transactions);
