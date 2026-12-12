using RideSync.Application.Common.Exceptions;
using RideSync.Application.Dtos;
using RideSync.Domain.Entities;
namespace RideSync.Application.Interfaces.Repositories;

/// One unit-of-work transaction. Single responsibility: commit/dispose of the transaction
/// begun through <see cref="IUnitOfWork.BeginTransactionAsync"/> (disposing without commit = rollback).
public interface IUnitOfWorkTransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken ct = default);
}
