using RideSync.Domain.Entities;
using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Facades;
using RideSync.Application.Features.Rides;
using RideSync.Application.Features.Users;
using RideSync.Application.Features.Wallet;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Web.Services;

namespace RideSync.Web.Models.ViewModels;

/// Driver map panel model. Single responsibility: everything the _DriverPanel partial needs —
/// active ride, available requests, today's earnings (from the stored procedure) and the rating aggregate.
public class DriverPanelVm
{
    public Ride? Active { get; set; }
    public List<AvailableRide> Available { get; set; } = [];
    public double TodayEarnings { get; set; }
    public int TodayTrips { get; set; }
    public double? Rating { get; set; }
    public int RatingCount { get; set; }
}
