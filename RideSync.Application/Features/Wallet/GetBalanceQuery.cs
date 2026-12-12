using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Wallet;

/// Load just a user's balance in cents (query). Single responsibility: define this minimal read request.
public record GetBalanceQuery(Guid UserId) : IRequest<long>;
