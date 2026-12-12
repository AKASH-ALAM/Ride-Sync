using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// Load pending rides for drivers (query), optionally filtered to the driver's vehicle class.
/// Single responsibility: define the read request — cache-aside lives in the handler.
public record GetAvailableRidesQuery(string? DriverVehicle = null) : IRequest<List<AvailableRide>>;
