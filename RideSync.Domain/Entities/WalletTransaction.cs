namespace RideSync.Domain.Entities;

/// One wallet ledger entry (credit or debit). Single responsibility: the money-movement record.
/// Balance changes themselves are atomic UPDATEs in IUserRepository — this row is their audit trail.
public class WalletTransaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid? RideId { get; set; }
    public string Type { get; set; } = "credit";   // credit | debit
    public long AmountCents { get; set; }
    public string Description { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
