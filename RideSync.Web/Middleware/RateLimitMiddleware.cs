using System.Security.Claims;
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

namespace RideSync.Web.Middleware;

/// <summary>
/// Enforces the [RateLimit("policy")] attribute (or the "default" policy) per user/IP via IRateLimiter,
/// rejecting with 429 + Retry-After before the request reaches MVC.
/// Single responsibility: request throttling at the HTTP edge — policy declaration lives in RateLimitAttribute,
/// counting lives behind the Application port IRateLimiter.
/// </summary>
public class RateLimitMiddleware(RequestDelegate next, IConfiguration config)
{
    public async Task InvokeAsync(HttpContext ctx, IRateLimiter limiter)
    {
        var policyName = ctx.GetEndpoint()?.Metadata.GetMetadata<RateLimitAttribute>()?.Policy ?? "default";
        var policy = config.GetSection($"RateLimits:{policyName}").Get<RateLimitPolicy>() ?? new RateLimitPolicy();

        // Authenticated users are limited per user; anonymous callers (login/register) per IP.
        // JWT auth has already run, so User is populated when a token was sent.
        var who = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier) is { } uid
            ? $"user:{uid}" : $"ip:{ctx.Connection.RemoteIpAddress}";

        var r = await limiter.CheckAsync($"{policyName}:{who}", policy.Limit, TimeSpan.FromSeconds(policy.WindowSeconds));

        ctx.Response.Headers["X-RateLimit-Limit"] = r.Limit.ToString();
        ctx.Response.Headers["X-RateLimit-Remaining"] = r.Remaining.ToString();

        if (!r.Allowed)
        {
            var retry = Math.Max(1, (int)Math.Ceiling(r.RetryAfter.TotalSeconds));
            ctx.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            ctx.Response.Headers.RetryAfter = retry.ToString();
            ctx.Response.ContentType = "text/html; charset=utf-8";
            await ctx.Response.WriteAsync($"<h2>429 – Too many requests</h2><p>Slow down and retry in {retry}s.</p><a href=\"/\">Home</a>");
            return;
        }
        await next(ctx);
    }
}
