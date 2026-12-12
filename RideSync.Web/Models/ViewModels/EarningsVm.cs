using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Facades;
using RideSync.Application.Features.Rides;
using RideSync.Application.Features.Users;
using RideSync.Application.Features.Wallet;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using RideSync.Web.Services;

namespace RideSync.Web.Models.ViewModels;

/// Driver earnings report page model (last 30 days). Single responsibility: carry the per-day rows
/// from the usp_GetDriverEarnings stored procedure plus their totals to the Earnings view.
public class EarningsVm
{
    public List<DriverEarningDay> Days { get; set; } = [];
    public double TotalFare { get; set; }
    public int Trips { get; set; }
}
