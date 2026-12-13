using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using RideSync.Infrastructure.Data;
using RideSync.Infrastructure.Redis;
using RideSync.Infrastructure.Persistence.Repositories;
using RideSync.Web.Middleware;
using RideSync.Application.Common;
using RideSync.Application.Dtos;
using RideSync.Application.Facades;
using RideSync.Application.Features.Rides;
using RideSync.Application.Features.Users;
using RideSync.Application.Features.Wallet;
using RideSync.Application.Interfaces.Fares;
using RideSync.Application.Interfaces.Repositories;
using RideSync.Application.Interfaces.Services;
using RideSync.Application.Fares;
using RideSync.Domain.Entities;
using RideSync.Web.Services;
using Serilog;
using StackExchange.Redis;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    var cfg = builder.Configuration;

    builder.Host.UseSerilog((ctx, services, lc) =>
    {
        lc.ReadFrom.Configuration(ctx.Configuration)
          .ReadFrom.Services(services)
          .Enrich.FromLogContext();
        if (!ctx.Configuration.GetSection("Serilog:WriteTo").Exists())
            lc.WriteTo.Console();
    }, preserveStaticLogger: true);

    builder.Services.AddControllersWithViews(o => o.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()));
    builder.Services.AddDbContext<AppDb>(o => o.UseSqlServer(cfg.GetConnectionString("Default")));

    // ── Clean Architecture wiring (Web = composition root; dependencies point inward) ──
    // Application: MediatR CQRS handlers (assembly scan) + fare factory.
    // Infrastructure: EF Unit of Work/repositories + Redis adapters behind the Application ports.
    // Web: SignalR hub/notifier adapters, MVC controllers dispatching commands/queries via IMediator.
    // ONE Redis multiplexer for the whole app: it is thread-safe and pipelines every command over a few sockets.
    builder.Services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(cfg.GetConnectionString("Redis")!));
    builder.Services.AddMediatR(c => c.RegisterServicesFromAssembly(typeof(RideService).Assembly));
    builder.Services.AddSingleton<IFareCalculatorFactory>(FareCalculatorFactory.Instance);
    builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();
    builder.Services.AddSingleton<IDistributedLock, RedisLock>();
    builder.Services.AddSingleton<IRateLimiter, RedisRateLimiter>();
    builder.Services.AddSingleton<RedisCache>();
    builder.Services.AddSingleton<IRideCache>(sp => sp.GetRequiredService<RedisCache>());
    builder.Services.AddSingleton<Idempotency>();
    builder.Services.AddSingleton<IIdempotencyStore>(sp => sp.GetRequiredService<Idempotency>());
    builder.Services.AddSingleton<DriverPresence>();
    builder.Services.AddSingleton<IDriverPresence>(sp => sp.GetRequiredService<DriverPresence>());
    builder.Services.AddSingleton<IRideNotifier, SignalRRideNotifier>();
    // SignalR with a Redis backplane: events published on one web server reach clients connected to any other server.
    builder.Services.AddSignalR().AddStackExchangeRedis(cfg.GetConnectionString("Redis")!, o => o.Configuration.ChannelPrefix = RedisChannel.Literal("RideSync"));
    builder.Services.AddScoped<WalletService>();
    builder.Services.AddScoped<RideService>();
    builder.Services.AddScoped<AccountService>();
    builder.Services.AddSingleton<LabService>();

    builder.Services.AddAuthentication("Cookies").AddCookie("Cookies", o =>
    {
        o.LoginPath = "/Account/Login";
        o.AccessDeniedPath = "/Account/Login";
        o.ExpireTimeSpan = TimeSpan.FromDays(7);
        o.Cookie.HttpOnly = true;
        // A cookie can outlive its user (account deleted, database reset). Check the user still exists on every request;
        // if not, reject the cookie so the visitor is sent to the login page instead of hitting a crash deeper in the app.
        o.Events.OnValidatePrincipal = async ctx =>
        {
            var id = ctx.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var sender = ctx.HttpContext.RequestServices.GetRequiredService<ISender>();
            if (!Guid.TryParse(id, out var uid) || await sender.Send(new GetUserByIdQuery(uid)) is null)
            {
                ctx.RejectPrincipal();
                await ctx.HttpContext.SignOutAsync("Cookies");
            }
        };
    });
    builder.Services.AddAuthorization();

    var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDb>();
        db.Database.EnsureCreated();
        await AppDbInitializer.InstallStoredProceduresAsync(db);   // usp_GetDriverEarnings (CREATE OR ALTER, idempotent)
    }

    if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Home/Error");
    app.UseStaticFiles();
    app.UseSerilogRequestLogging();
    app.UseRouting();
    app.UseAuthentication();
    app.UseMiddleware<RateLimitMiddleware>();   // after auth (knows the user), before MVC (cheap early rejection)
    app.UseAuthorization();
    app.MapHub<RideHub>("/hubs/ride");
    app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
    app.Run();
    Log.CloseAndFlush();
}
catch (HostAbortedException)
{
    // Expected when WebApplicationFactory<Program> or EF tooling boots the entry point to inspect the host.
}
catch (Exception ex)
{
    Log.Fatal(ex, "RideSync.Web terminated unexpectedly");
    Log.CloseAndFlush();
    throw;
}

public partial class Program;
