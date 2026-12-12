using RideSync.Application.Fares;
namespace RideSync.Application.Interfaces.Fares;

/// <summary>
/// One vehicle's fare calculator (Factory pattern product). Single responsibility: price rides
/// for its own vehicle class — fare + ETA from distance/surge. Created by <see cref="IFareCalculatorFactory"/>.
/// </summary>
public interface IFareCalculator
{
    VehicleType Vehicle { get; }
    double CalculateFare(double km, double surge);
    int EtaMinutes(double km);
}
