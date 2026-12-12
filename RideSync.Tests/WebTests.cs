using System.Net;

namespace RideSync.Tests;

/// HTTP-level tests: rate-limit throttling on the login page (429 + Retry-After)
/// and basic page rendering / auth redirects through the real pipeline.
public class WebTests
{
    [Fact]
    public async Task Login_page_is_throttled_with_429_and_Retry_After()
    {
        using var f = new WebFactory(new() { ["RateLimits:auth:Limit"] = "5", ["RateLimits:auth:WindowSeconds"] = "60" });
        var c = f.CreateClient();
        var codes = new List<HttpStatusCode>(); HttpResponseMessage? last = null;
        for (var i = 0; i < 8; i++) { last = await c.GetAsync("/Account/Login"); codes.Add(last.StatusCode); }
        Assert.Equal(5, codes.Count(x => x == HttpStatusCode.OK));
        Assert.Equal(3, codes.Count(x => x == HttpStatusCode.TooManyRequests));
        Assert.True(last!.Headers.Contains("Retry-After"));
        Assert.Equal("0", last.Headers.GetValues("X-RateLimit-Remaining").Single());
    }

    [Fact]
    public async Task Pages_render_and_protected_pages_redirect_to_login()
    {
        using var f = new WebFactory();
        var c = f.CreateClient(new() { AllowAutoRedirect = false });
        Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/Lab")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/Account/Register")).StatusCode);
        var r = await c.GetAsync("/Rides");
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        Assert.Contains("/Account/Login", r.Headers.Location!.ToString());
    }
}
