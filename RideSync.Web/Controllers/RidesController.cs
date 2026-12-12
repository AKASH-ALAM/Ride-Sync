using System.Text.Json;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideSync.Web.Middleware;
using RideSync.Domain.Entities;
using RideSync.Web.Models.ViewModels;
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

namespace RideSync.Web.Controllers;

/// <summary>
/// Thin over CQRS: controllers only bind input, dispatch a MediatR command/query, and shape the response.
/// All use-case logic lives in Application handlers; all persistence goes through Repository + Unit of Work.
/// </summary>
[Authorize]
public class RidesController(ISender sender) : Controller
{
    /// One URL, two screens: map + panel, the panel depends on the logged-in role. The panel is re-fetched by JS on every realtime event.
    public IActionResult Index() => View(User.IsInRole(Roles.Driver) ? "Driver" : "Rider");

    public async Task<IActionResult> Panel()
    {
        var uid = this.UserId();
        if (User.IsInRole(Roles.Driver))
        {
            var active = await sender.Send(new GetActiveRideQuery(uid));
            var me = await sender.Send(new GetUserByIdQuery(uid));
            // Today's earnings come from the usp_GetDriverEarnings stored procedure (one row per day).
            var today = DateTime.UtcNow.Date;
            var todayRow = (await sender.Send(new GetDriverEarningsQuery(uid, today, today.AddDays(1)))).FirstOrDefault();
            return PartialView("_DriverPanel", new DriverPanelVm
            {
                Active = active, Available = active is null ? await sender.Send(new GetAvailableRidesQuery(me!.VehicleType)) : [],
                TodayEarnings = todayRow?.TotalFare ?? 0, TodayTrips = todayRow?.Trips ?? 0, Rating = me!.AvgRating, RatingCount = me.RatingCount
            });
        }
        var balance = await sender.Send(new GetBalanceQuery(uid)) / 100.0;
        var activeRide = await sender.Send(new GetActiveRideQuery(uid));
        return PartialView("_RiderPanel", new RiderPanelVm { Active = activeRide, Unrated = activeRide is null ? await sender.Send(new GetUnratedRideQuery(uid)) : null, Balance = balance });
    }

    [HttpGet, Authorize(Roles = Roles.Rider)]
    public async Task<IActionResult> Estimate(double plat, double plng, double dlat, double dlng)
    {
        var r = await sender.Send(new EstimateRideQuery(plat, plng, dlat, dlng));
        return r.Ok ? Json(r.Value) : BadRequest(new { message = r.Error });
    }

    [HttpPost, Authorize(Roles = Roles.Rider), RateLimit("ride-request")]
    public async Task<IActionResult> RequestRide(string pickup, string drop, double plat, double plng, double dlat, double dlng,
        string vehicle, string payment, string idempotencyKey) =>
        this.Flash(await sender.Send(new RequestRideCommand(this.UserId(), new RideRequestInput(pickup, drop, plat, plng, dlat, dlng, vehicle, payment), idempotencyKey)),
            "Looking for a driver near you…", "Index");

    [HttpPost, Authorize(Roles = Roles.Driver)]
    public async Task<IActionResult> Accept(Guid id) =>
        this.Flash(await sender.Send(new AcceptRideCommand(id, this.UserId())), "Ride accepted — head to the pickup point.", "Index");

    [HttpPost]
    public async Task<IActionResult> Status(Guid id, string status)
    {
        var r = await sender.Send(new UpdateRideStatusCommand(id, this.UserId(), status));
        var msg = status == RideStatus.Completed && r.Ok && User.IsInRole(Roles.Driver)
            ? $"Trip completed — ৳{r.Value!.Fare:0} added to your wallet 💰"
            : $"Ride is now: {status.Replace('_', ' ')}";
        return this.Flash(r, msg, "Index");
    }

    [HttpPost, Authorize(Roles = Roles.Rider)]
    public async Task<IActionResult> Rate(Guid id, int stars) =>
        this.Flash(await sender.Send(new RateRideCommand(id, this.UserId(), stars)), "Thanks for rating your driver!", "Index");

    public async Task<IActionResult> History() => View(new HistoryVm { Rides = await sender.Send(new GetRideHistoryQuery(this.UserId(), 100)) });

    /// <summary>Last-30-days earnings report for drivers, produced by the usp_GetDriverEarnings stored procedure.</summary>
    [Authorize(Roles = Roles.Driver)]
    public async Task<IActionResult> Earnings()
    {
        var to = DateTime.UtcNow.Date.AddDays(1);
        var days = await sender.Send(new GetDriverEarningsQuery(this.UserId(), to.AddDays(-30), to));
        return View(new EarningsVm { Days = days, TotalFare = days.Sum(d => d.TotalFare), Trips = days.Sum(d => d.Trips) });
    }

    public async Task<IActionResult> Receipt(Guid id)
    {
        var ride = await sender.Send(new GetRideForUserQuery(id, this.UserId()));
        return ride is null ? NotFound() : View(ride);
    }

    public static string RideJson(Ride? r) => r is null ? "null" : JsonSerializer.Serialize(new
    {
        id = r.Id, status = r.Status, plat = r.PickupLat, plng = r.PickupLng, dlat = r.DropLat, dlng = r.DropLng
    });
}
