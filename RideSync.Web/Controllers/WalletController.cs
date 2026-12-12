using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideSync.Web.Middleware;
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
using RideSync.Domain.Entities;
using RideSync.Web.Services;

namespace RideSync.Web.Controllers;

[Authorize, RateLimit("wallet")]
public class WalletController(ISender sender) : Controller
{
    private const long MaxCents = 10_000_000;

    public async Task<IActionResult> Index()
    {
        var uid = this.UserId();
        var details = await sender.Send(new GetWalletQuery(uid));
        return View(new WalletVm
        {
            Balance = details.BalanceCents / 100.0,
            Transactions = details.Transactions
        });
    }

    [HttpPost]
    public async Task<IActionResult> TopUp(decimal amount)
    {
        var cents = (long)Math.Round(amount * 100);
        if (cents <= 0 || cents > MaxCents) TempData["err"] = "Invalid amount";
        else { await sender.Send(new CreditWalletCommand(this.UserId(), cents, "Wallet top-up")); TempData["ok"] = "Money added"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Withdraw(decimal amount)
    {
        var cents = (long)Math.Round(amount * 100);
        if (cents <= 0 || cents > MaxCents) TempData["err"] = "Invalid amount";
        else if (await sender.Send(new DebitWalletCommand(this.UserId(), cents, "Withdrawal")) is null) TempData["err"] = "Insufficient balance";
        else TempData["ok"] = "Withdrawal successful";
        return RedirectToAction(nameof(Index));
    }
}
