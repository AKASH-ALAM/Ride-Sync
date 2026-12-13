using RideSync.Application.Common;
using RideSync.Application.Common.Exceptions;
using RideSync.Application.Fares;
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
        if (cmd.Role is not (Roles.Rider or Roles.Driver))
            return Result<User>.Fail(Outcome.Invalid, "Invalid role");

        string? vehicleNumber = null;
        string? vehicleType = null;
        if (cmd.Role == Roles.Driver)
        {
            if (string.IsNullOrWhiteSpace(cmd.Vehicle))
                return Result<User>.Fail(Outcome.Invalid, "Vehicle number is required for drivers");
            vehicleNumber = cmd.Vehicle.Trim();
            vehicleType = string.IsNullOrWhiteSpace(cmd.VehicleType) ? "car" : cmd.VehicleType.Trim().ToLowerInvariant();
            if (!Pricing.Vehicles.ContainsKey(vehicleType))
                return Result<User>.Fail(Outcome.Invalid, "Invalid vehicle type");
        }

        var user = new User
        {
            Name = cmd.Name.Trim(), Email = cmd.Email.Trim().ToLowerInvariant(), Role = cmd.Role,
            VehicleNumber = vehicleNumber, VehicleType = vehicleType,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(cmd.Password)
        };
        uow.Users.Add(user);
        try { await uow.SaveChangesAsync(ct); }
        catch (DuplicateKeyException) // the unique index is the real guard; check-then-insert would itself be a race
        { return Result<User>.Fail(Outcome.Conflict, "Email already registered"); }
        return Result<User>.Success(user);
    }
}
