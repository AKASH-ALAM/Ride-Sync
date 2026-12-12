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

/// Integration tests for the fare estimate use case (EstimateRideQuery via the RideService facade):
/// three priced options, bad-input rejection, and surge reacting to pending demand.
public class EstimateTests
{
    [Fact]
    public async Task Estimate_returns_three_priced_options_and_rejects_bad_input()
    {
        using var f = new WebFactory();
        var ok = await f.InScope(sp => sp.GetRequiredService<RideService>().EstimateAsync(23.7461, 90.3742, 23.7937, 90.4066));
        Assert.True(ok.Ok); Assert.Equal(3, ok.Value!.Options.Count); Assert.All(ok.Value.Options, o => Assert.True(o.Fare >= 40));

        var same = await f.InScope(sp => sp.GetRequiredService<RideService>().EstimateAsync(23.7461, 90.3742, 23.7461, 90.3742));
        Assert.Equal(Outcome.Invalid, same.Outcome);
        var bad = await f.InScope(sp => sp.GetRequiredService<RideService>().EstimateAsync(999, 90, 23, 90));
        Assert.Equal(Outcome.Invalid, bad.Outcome);
    }

    [Fact]
    public async Task Surge_rises_when_requests_outnumber_online_drivers()
    {
        using var f = new WebFactory();
        for (var i = 0; i < 4; i++)
        {
            var rider = await f.NewUser(Roles.Rider);
            Assert.True((await f.InScope(sp => sp.GetRequiredService<RideService>().RequestAsync(rider, WebFactory.Input("A", "B"), null))).Ok);
        }
        var est = await f.InScope(sp => sp.GetRequiredService<RideService>().EstimateAsync(23.7461, 90.3742, 23.7937, 90.4066));
        Assert.True(est.Value!.Surge > 1.0);
    }
}
