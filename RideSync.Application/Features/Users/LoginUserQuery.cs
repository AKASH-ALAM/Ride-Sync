using RideSync.Application.Common;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Users;

/// Verify credentials (query). Single responsibility: define the login request —
/// email lookup + BCrypt verification live in LoginUserQueryHandler.
public record LoginUserQuery(string Email, string Password) : IRequest<User?>;
