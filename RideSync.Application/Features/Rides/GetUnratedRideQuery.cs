using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// Most recent completed-but-unrated ride (query, drives the "Rate your driver" card).
/// Single responsibility: define this read request.
public record GetUnratedRideQuery(Guid RiderId) : IRequest<Ride?>;
