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

namespace RideSync.Tests;

/// Pure unit tests for the pricing maths (no infrastructure needed): fare ordering, minimum fare,
/// the surge formula and haversine distance. One test class per file (SRP).
public class PricingTests
{
    [Fact]
    public void Fare_grows_with_distance_and_vehicle_class()
    {
        var bike = Pricing.Fare(Pricing.Vehicles["bike"], 5, 1);
        var car = Pricing.Fare(Pricing.Vehicles["car"], 5, 1);
        var xl = Pricing.Fare(Pricing.Vehicles["xl"], 5, 1);
        Assert.True(bike < car && car < xl);
        Assert.True(Pricing.Fare(Pricing.Vehicles["car"], 10, 1) > car);
    }

    [Fact]
    public void Minimum_fare_applies() => Assert.Equal(40, Pricing.Fare(Pricing.Vehicles["bike"], 0.2, 1));

    [Theory]
    [InlineData(0, 5, 1.0)]    // plenty of drivers
    [InlineData(4, 2, 1.4)]    // (4+1)/2 = 2.5 → 1 + .25*1.5
    [InlineData(100, 1, 2.0)]  // capped
    [InlineData(3, 0, 1.8)]    // no drivers at all: (3+1)/1 = 4 → 1 + .25*3 = 1.75 → 1.8
    public void Surge_follows_demand_over_supply(int pending, int drivers, double expected) =>
        Assert.Equal(expected, Pricing.Surge(pending, drivers));

    [Fact]
    public void Haversine_is_roughly_right() =>
        Assert.InRange(Pricing.Haversine(23.7461, 90.3742, 23.7937, 90.4066), 6.0, 7.5);   // Dhaka: Mohammadpur → Gulshan
}
