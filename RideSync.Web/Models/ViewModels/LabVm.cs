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

/// Race Lab page model. Single responsibility: carry the safe-vs-unsafe experiment reports to the Lab view.
public class LabVm
{
    public AcceptLabReport? SafeAccept { get; set; }
    public AcceptLabReport? UnsafeAccept { get; set; }
    public WalletLabReport? SafeWallet { get; set; }
    public WalletLabReport? UnsafeWallet { get; set; }
}
