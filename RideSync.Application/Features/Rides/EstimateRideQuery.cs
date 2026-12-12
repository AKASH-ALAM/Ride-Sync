using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using MediatR;

namespace RideSync.Application.Features.Rides;

/// Pre-booking fare estimate (query). Single responsibility: define the estimate request —
/// distance/surge/factory pricing live in EstimateRideQueryHandler.
public record EstimateRideQuery(double Plat, double Plng, double Dlat, double Dlng) : IRequest<Result<Estimate>>;
