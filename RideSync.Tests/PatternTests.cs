using RideSync.Domain.Entities;
using RideSync.Application;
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

/// Pure unit tests for the pattern layer (no SQL Server / Redis needed):
/// Factory pattern (per-vehicle fare calculators) + Builder pattern (ride creation).
public class PatternTests
{
    [Fact]
    public void Factory_creates_the_typed_calculator_for_each_vehicle()
    {
        var f = FareCalculatorFactory.Instance;
        Assert.IsType<BikeFareCalculator>(f.Create("bike"));
        Assert.IsType<CarFareCalculator>(f.Create("car"));
        Assert.IsType<XlFareCalculator>(f.Create("xl"));
        Assert.Equal(3, f.All.Count);
        Assert.Equal("car", f.Create("car").Vehicle.Id);
    }

    [Theory]
    [InlineData("bike")]
    [InlineData("car")]
    [InlineData("xl")]
    public void Factory_calculators_match_the_Pricing_formula(string vehicleId)
    {
        var v = Pricing.Vehicles[vehicleId];
        var calc = FareCalculatorFactory.Instance.Create(vehicleId);
        Assert.Equal(Pricing.Fare(v, 5, 1.5), calc.CalculateFare(5, 1.5));
        Assert.Equal(Pricing.DurationMin(v, 5), calc.EtaMinutes(5));
        Assert.True(FareCalculatorFactory.Instance.Create("bike").CalculateFare(5, 1)
                    < FareCalculatorFactory.Instance.Create("xl").CalculateFare(5, 1));
    }

    [Fact]
    public void Factory_throws_for_an_unknown_vehicle()
    {
        Assert.Throws<ArgumentException>(() => FareCalculatorFactory.Instance.Create("rocket"));
        Assert.Throws<ArgumentException>(() => FareCalculatorFactory.Instance.Create(null!));
    }

    private static RideBuilder FullBuilder(Guid riderId) => new RideBuilder()
        .ForRider(riderId)
        .From("  A place  ", 23.7461, 90.3742)
        .To("B place", 23.7937, 90.4066)
        .WithVehicle("car")
        .WithPayment("wallet")
        .WithQuote(6.4, 17, 1.5, 210);

    [Fact]
    public void Builder_builds_a_ride_with_all_fields()
    {
        var riderId = Guid.NewGuid();
        var ride = FullBuilder(riderId).Build();

        Assert.Equal(riderId, ride.RiderId);
        Assert.Equal("A place", ride.Pickup);          // trimmed by the builder
        Assert.Equal("B place", ride.Drop);
        Assert.Equal(23.7461, ride.PickupLat);
        Assert.Equal(90.4066, ride.DropLng);
        Assert.Equal("car", ride.VehicleType);
        Assert.Equal("wallet", ride.PaymentMethod);
        Assert.Equal(6.4, ride.DistanceKm);
        Assert.Equal(17, ride.DurationMin);
        Assert.Equal(1.5, ride.Surge);
        Assert.Equal(210, ride.Fare);
        Assert.Equal(RideStatus.Pending, ride.Status);
        Assert.Null(ride.DriverId);
    }

    [Fact]
    public void Builder_throws_when_a_required_part_is_missing()
    {
        var riderId = Guid.NewGuid();
        // no rider
        Assert.Throws<InvalidOperationException>(() => new RideBuilder()
            .From("A", 1, 2).To("B", 3, 4).WithVehicle("car").WithPayment("cash").WithQuote(5, 10, 1, 100).Build());
        // no server quote (fare must never default to 0)
        Assert.Throws<InvalidOperationException>(() => new RideBuilder()
            .ForRider(riderId).From("A", 1, 2).To("B", 3, 4).WithVehicle("car").WithPayment("cash").Build());
        // bogus payment method
        Assert.Throws<InvalidOperationException>(() => FullBuilder(riderId).WithPayment("card").Build());
    }

    [Fact]
    public async Task Register_rejects_unknown_role_or_vehicle_type()
    {
        var handler = new RegisterUserCommandHandler(null!);

        var badRole = await handler.Handle(new RegisterUserCommand("Admin", "a@t.dev", "secret1", "Admin", null, null), default);
        Assert.Equal(Outcome.Invalid, badRole.Outcome);

        var badVehicle = await handler.Handle(new RegisterUserCommand("Driver", "d@t.dev", "secret1", Roles.Driver, "DHA-1234", "rocket"), default);
        Assert.Equal(Outcome.Invalid, badVehicle.Outcome);
    }
}
