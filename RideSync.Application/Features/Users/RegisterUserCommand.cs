using RideSync.Application.Common;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Users;

/// Register a new account (command). Single responsibility: define the registration request —
/// validation, BCrypt hashing and the duplicate-email race live in RegisterUserCommandHandler.
public record RegisterUserCommand(string Name, string Email, string Password, string Role, string? Vehicle, string? VehicleType) : IRequest<Result<User>>;
