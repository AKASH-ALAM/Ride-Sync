using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authentication;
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

[RateLimit("auth")] // strict per-IP limit on login/register: brute-force protection
public class AccountController(ISender sender) : Controller
{
    [HttpGet] public IActionResult Register(string? role) => View(new RegisterVm { Role = role == Roles.Driver ? Roles.Driver : Roles.Rider });

    [HttpPost]
    public async Task<IActionResult> Register(RegisterVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        if (vm.Role is not (Roles.Rider or Roles.Driver)) { ModelState.AddModelError("Role", "Invalid role"); return View(vm); }

        var r = await sender.Send(new RegisterUserCommand(vm.Name, vm.Email, vm.Password, vm.Role, vm.VehicleNumber, vm.VehicleType));
        if (!r.Ok) { ModelState.AddModelError("", r.Error!); return View(vm); }
        await SignIn(r.Value!);
        return RedirectToAction("Index", "Rides");
    }

    [HttpGet] public IActionResult Login() => View(new LoginVm());

    [HttpPost]
    public async Task<IActionResult> Login(LoginVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var user = await sender.Send(new LoginUserQuery(vm.Email, vm.Password));
        if (user is null) { ModelState.AddModelError("", "Invalid email or password"); return View(vm); }
        await SignIn(user);
        return RedirectToAction("Index", "Rides");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("Cookies");
        return RedirectToAction("Index", "Home");
    }

    private Task SignIn(User u) => HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(new ClaimsIdentity(
        [new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()), new Claim(ClaimTypes.Name, u.Name), new Claim(ClaimTypes.Role, u.Role)], "Cookies")));
}
