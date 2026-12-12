using RideSync.Domain.Entities;

namespace RideSync.Web.Models.ViewModels;

/// Wallet page model. Single responsibility: balance + recent ledger rows for the Wallet view.
public class WalletVm
{
    public double Balance { get; set; }
    public List<WalletTransaction> Transactions { get; set; } = [];
}
