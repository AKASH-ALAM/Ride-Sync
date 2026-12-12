using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Features.Rides;
using RideSync.Application.Features.Users;
using RideSync.Application.Features.Wallet;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Facades;

/// <summary>
/// Back-compat facade for accounts: dispatches RegisterUserCommand/LoginUserQuery through MediatR.
/// Single responsibility: the service-shaped account API — logic (validation, BCrypt) in Features/Users handlers.
/// </summary>
public class AccountService(ISender sender)
{
    public Task<Result<User>> RegisterAsync(string name, string email, string password, string role, string? vehicle, string? vehicleType) =>
        sender.Send(new RegisterUserCommand(name, email, password, role, vehicle, vehicleType));

    public Task<User?> LoginAsync(string email, string password) => sender.Send(new LoginUserQuery(email, password));
}
