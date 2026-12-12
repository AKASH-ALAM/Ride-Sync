using RideSync.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace RideSync.Infrastructure.Data;

/// <summary>
/// The project uses EnsureCreated (no EF migrations), so stored procedures from Infrastructure/Sql
/// are (re)installed on startup — CREATE OR ALTER makes it idempotent across restarts.
/// </summary>
public static class AppDbInitializer
{
    public static async Task InstallStoredProceduresAsync(AppDb db, CancellationToken ct = default)
    {
        var stream = typeof(AppDbInitializer).Assembly.GetManifestResourceStream("RideSync.Infrastructure.Sql.usp_GetDriverEarnings.sql")
            ?? throw new InvalidOperationException("Embedded stored-procedure script not found.");
        using var reader = new StreamReader(stream);
        var sql = await reader.ReadToEndAsync(ct);
        await db.Database.ExecuteSqlRawAsync(sql, ct);
    }
}
