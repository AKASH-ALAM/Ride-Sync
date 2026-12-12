using RideSync.Application.Common;
using RideSync.Application.Common.Exceptions;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Users;

/// <summary>
/// Registers a user: validates input, hashes the password (BCrypt), and relies on the unique email
/// index as the real guard (check-then-insert would itself be a race) — a violation becomes Conflict.
/// Single responsibility: this one use case (account registration).
/// </summary>
public class RegisterUserCommandHandler(IUnitOfWork uow) : IRequestHandler<RegisterUserCommand, Result<User>>
{
    public async Task<Result<User>> Handle(RegisterUserCommand cmd, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(cmd.Name) || string.IsNullOrWhiteSpace(cmd.Email) || (cmd.Password?.Length ?? 0) < 6)
            return Result<User>.Fail(Outcome.Invalid, "Name, email and a 6+ character password are required");
        if (cmd.Role == Roles.Driver && string.IsNullOrWhiteSpace(cmd.Vehicle))
            return Result<User>.Fail(Outcome.Invalid, "Vehicle number is required for drivers");

        var user = new User
        {
            Name = cmd.Name.Trim(), Email = cmd.Email.Trim().ToLowerInvariant(), Role = cmd.Role, VehicleNumber = cmd.Vehicle, VehicleType = cmd.Role == Roles.Driver ? (cmd.VehicleType ?? "car") : null,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(cmd.Password)
        };
        uow.Users.Add(user);
        try { await uow.SaveChangesAsync(ct); }
        catch (DuplicateKeyException) // the unique index is the real guard; check-then-insert would itself be a race
        { return Result<User>.Fail(Outcome.Conflict, "Email already registered"); }
        return Result<User>.Success(user);
    }
}
