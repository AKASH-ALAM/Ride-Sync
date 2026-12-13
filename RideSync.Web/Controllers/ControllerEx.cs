using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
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

public static class ControllerEx
{
    public static Guid UserId(this Controller c) => Guid.Parse(c.User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// fetch() calls from the map UI send this header and get JSON; plain form posts get a redirect + flash message.
    public static bool IsAjax(this Controller c) => c.Request.Headers["X-Requested-With"] == "fetch";

    public static IActionResult Flash<T>(this Controller c, Result<T> r, string successMessage, string redirectAction, string controller = "Rides")
    {
        var message = r.Ok ? successMessage : r.Error;
        if (c.IsAjax()) return c.Json(new { ok = r.Ok, outcome = r.Outcome.ToString().ToLowerInvariant(), message });
        c.TempData[r.Ok ? "ok" : "err"] = message;
        return c.RedirectToAction(redirectAction, controller);
    }
}
