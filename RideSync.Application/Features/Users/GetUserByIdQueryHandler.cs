using RideSync.Application.Common;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Users;

/// <summary>
/// Answers GetUserByIdQuery (untracked read). Single responsibility: this one lookup —
/// used by the driver panel for rating/vehicle display.
/// </summary>
public class GetUserByIdQueryHandler(IUnitOfWork uow) : IRequestHandler<GetUserByIdQuery, User?>
{
    public Task<User?> Handle(GetUserByIdQuery q, CancellationToken ct) => uow.Users.GetByIdAsync(q.UserId);
}
