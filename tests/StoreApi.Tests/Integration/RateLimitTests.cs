using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using StoreApi.Modules.Identity;
using StoreApi.Tests.Infrastructure;

namespace StoreApi.Tests.Integration;

[Collection(ApiCollection.Name)]
public class RateLimitTests(StoreApiFactory factory)
{
    private const int Limit = 3;

    private sealed record ErrorBody(string Error);

    // A fresh host per test gives a fresh limiter, with a limit low enough to hit quickly.
    private WebApplicationFactory<Program> WithLowLimit() =>
        factory.WithWebHostBuilder(b => b.UseSetting("RateLimiting:Auth:PermitLimit", Limit.ToString()));

    private static Task<HttpResponseMessage> FailedLoginAsync(HttpClient client) =>
        client.PostAsJsonAsync("/api/auth/login", new LoginRequest(StoreApiFactory.AdminEmail, "WrongPassword!"));

    [Fact]
    public async Task Auth_requests_over_the_limit_get_429_with_retry_after_and_an_error_message()
    {
        await using var limited = WithLowLimit();
        var client = limited.CreateClient();

        for (var i = 0; i < Limit; i++)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await FailedLoginAsync(client)).StatusCode);
        }

        var rejected = await FailedLoginAsync(client);

        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
        Assert.NotNull(rejected.Headers.RetryAfter?.Delta);
        var body = await rejected.Content.ReadFromJsonAsync<ErrorBody>();
        Assert.StartsWith("Too many requests.", body!.Error);

        // The limit is shared by every /api/auth endpoint...
        var register = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest("Late", $"late_{Guid.NewGuid():N}@test.local", "Password123!"));
        Assert.Equal(HttpStatusCode.TooManyRequests, register.StatusCode);

        // ...but does not touch the rest of the API.
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/products")).StatusCode);
    }

    [Fact]
    public async Task Signed_in_users_are_not_blocked_by_anonymous_traffic_from_the_same_address()
    {
        // Token issued by the main host; both hosts share the signing key and database.
        var token = (await (await factory.CreateClient().PostAsJsonAsync("/api/auth/login",
                new LoginRequest(StoreApiFactory.AdminEmail, StoreApiFactory.AdminPassword)))
            .Content.ReadFromJsonAsync<AuthResponse>())!.Token;

        await using var limited = WithLowLimit();
        var anonymous = limited.CreateClient();
        for (var i = 0; i <= Limit; i++)
        {
            await FailedLoginAsync(anonymous);
        }
        Assert.Equal(HttpStatusCode.TooManyRequests, (await FailedLoginAsync(anonymous)).StatusCode);

        var signedIn = limited.CreateClient();
        signedIn.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        Assert.Equal(HttpStatusCode.OK, (await signedIn.GetAsync("/api/auth/me")).StatusCode);
    }
}
