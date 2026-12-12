using RideSync.Application.Common.Exceptions;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using RideSync.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace RideSync.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF adapter for <see cref="IUnitOfWorkTransaction"/>, wrapping EF's IDbContextTransaction.
/// Single responsibility: commit/dispose translation only (extracted from EfUnitOfWork so each file holds one class).
/// </summary>
internal sealed class EfUnitOfWorkTransaction(IDbContextTransaction tx) : IUnitOfWorkTransaction
{
    public Task CommitAsync(CancellationToken ct = default) => tx.CommitAsync(ct);
    public ValueTask DisposeAsync() => tx.DisposeAsync();
}
