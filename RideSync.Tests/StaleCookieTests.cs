using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RideSync.Domain.Entities;

namespace RideSync.Tests;

/// Regression test: a cookie whose user was deleted (DB reset) must redirect to login
/// instead of crashing deeper in the pipeline (OnValidatePrincipal in Program.cs).
public class StaleCookieTests
{
    [Fact]
    public async Task Cookie_for_a_deleted_user_redirects_to_login_instead_of_crashing()
    {
        using var f = new WebFactory();
        var user = await f.NewUser(Roles.Rider);
        var c = f.CreateClient(new() { AllowAutoRedirect = false, HandleCookies = true });

        // sign in through the real pipeline by crafting the cookie via a test-only login: register through the form
        var page = await c.GetStringAsync("/Account/Register");
        var token = System.Text.RegularExpressions.Regex.Match(page, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;
        var res = await c.PostAsync("/Account/Register", new FormUrlEncodedContent(new Dictionary<string, string>
        { ["Name"] = "Gone", ["Email"] = $"{Guid.NewGuid():N}@t.dev", ["Password"] = "secret1", ["Role"] = "Rider", ["__RequestVerificationToken"] = token }));
        Assert.Equal(System.Net.HttpStatusCode.Redirect, res.StatusCode);
        Assert.Equal(System.Net.HttpStatusCode.OK, (await c.GetAsync("/Rides")).StatusCode);            // logged in

        await f.InScope(async sp =>                                                                       // wipe every user (like a DB reset)
        {
            var db = sp.GetRequiredService<RideSync.Infrastructure.Data.AppDb>();
            await db.Database.ExecuteSqlRawAsync("DELETE FROM Transactions; DELETE FROM Rides; DELETE FROM Users;");
            return 0;
        });

        var after = await c.GetAsync("/Wallet");                                                          // used to throw "Sequence contains no elements"
        Assert.Equal(System.Net.HttpStatusCode.Redirect, after.StatusCode);
        Assert.Contains("/Account/Login", after.Headers.Location!.ToString());
    }
}
