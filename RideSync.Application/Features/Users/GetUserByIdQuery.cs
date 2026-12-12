using RideSync.Application.Common;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Users;

/// Load one user by id (query). Single responsibility: define this read request.
public record GetUserByIdQuery(Guid UserId) : IRequest<User?>;
