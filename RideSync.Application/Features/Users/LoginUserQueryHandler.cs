using RideSync.Application.Common;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Users;

/// <summary>
/// Answers LoginUserQuery: load by normalized email and verify the BCrypt hash.
/// Single responsibility: credential verification only (no session/cookie concerns — that's the Web layer's job).
/// </summary>
public class LoginUserQueryHandler(IUnitOfWork uow) : IRequestHandler<LoginUserQuery, User?>
{
    public async Task<User?> Handle(LoginUserQuery q, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(q.Password)) return null;
        var e = q.Email?.Trim().ToLowerInvariant();
        var user = e is null ? null : await uow.Users.GetByEmailAsync(e);
        return user is not null && BCrypt.Net.BCrypt.Verify(q.Password, user.PasswordHash) ? user : null;
    }
}
