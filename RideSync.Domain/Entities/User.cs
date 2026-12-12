using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideSync.Domain.Entities;

/// A user account (rider or driver). Single responsibility: account data + wallet balance
/// (integer cents so atomic SQL arithmetic never hits float rounding).
public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    [MaxLength(256)] public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = Roles.Rider;
    public string? VehicleNumber { get; set; }
    public string? VehicleType { get; set; }          // driver's vehicle class: bike | car | xl
    public int RatingSum { get; set; }                // driver rating aggregate (average = sum / count)
    public int RatingCount { get; set; }
    [NotMapped] public double? AvgRating => RatingCount == 0 ? null : Math.Round((double)RatingSum / RatingCount, 2);

    /// Wallet balance in cents: integers avoid float rounding and allow atomic SQL arithmetic.
    public long BalanceCents { get; set; }

    /// SQL Server rowversion: the DB bumps it automatically on every UPDATE. EF adds "WHERE RowVersion = @old" to UPDATEs;
    /// a stale writer updates 0 rows → DbUpdateConcurrencyException.
    [Timestamp] public byte[] RowVersion { get; set; } = [];
}
