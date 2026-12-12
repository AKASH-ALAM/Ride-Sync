using MediatR;
using Microsoft.Extensions.DependencyInjection;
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

namespace RideSync.Tests;

/// Integration tests for the earnings report: usp_GetDriverEarnings stored procedure,
/// reached through CQRS (GetDriverEarningsQuery → handler → IRideRepository → SP).
public class EarningsTests
{
    private static async Task<Ride> CompleteOneRideAsync(WebFactory f, Guid rider, Guid driver)
    {
        var ride = (await f.InScope(sp => sp.GetRequiredService<RideService>()
            .RequestAsync(rider, WebFactory.Input("A", "B"), null))).Value!;
        Assert.True((await f.InScope(sp => sp.GetRequiredService<RideService>().AcceptAsync(ride.Id, driver))).Ok);
        foreach (var s in new[] { "driver_arrived", "in_progress", "completed" })
            Assert.True((await f.InScope(sp => sp.GetRequiredService<RideService>().UpdateStatusAsync(ride.Id, driver, s))).Ok);
        return ride;
    }

    [Fact]
    public async Task Stored_procedure_sums_completed_trips_per_day_for_the_driver()
    {
        using var f = new WebFactory();
        var driver = await f.NewUser(Roles.Driver);
        var rider1 = await f.NewUser(Roles.Rider);
        var rider2 = await f.NewUser(Roles.Rider);

        var r1 = await CompleteOneRideAsync(f, rider1, driver);
        var r2 = await CompleteOneRideAsync(f, rider2, driver);

        var today = DateTime.UtcNow.Date;
        var days = await f.InScope(sp => sp.GetRequiredService<ISender>()
            .Send(new GetDriverEarningsQuery(driver, today, today.AddDays(1))));

        var day = Assert.Single(days);
        Assert.Equal(today, day.Day.Date);
        Assert.Equal(2, day.Trips);
        Assert.Equal(r1.Fare + r2.Fare, day.TotalFare);
    }

    [Fact]
    public async Task Stored_procedure_returns_nothing_outside_the_range_or_for_other_drivers()
    {
        using var f = new WebFactory();
        var driver = await f.NewUser(Roles.Driver);
        var otherDriver = await f.NewUser(Roles.Driver);
        var rider = await f.NewUser(Roles.Rider);
        await CompleteOneRideAsync(f, rider, driver);

        var today = DateTime.UtcNow.Date;
        var yesterday = await f.InScope(sp => sp.GetRequiredService<ISender>()
            .Send(new GetDriverEarningsQuery(driver, today.AddDays(-2), today.AddDays(-1))));
        Assert.Empty(yesterday);

        var wrongDriver = await f.InScope(sp => sp.GetRequiredService<ISender>()
            .Send(new GetDriverEarningsQuery(otherDriver, today, today.AddDays(1))));
        Assert.Empty(wrongDriver);
    }
}
