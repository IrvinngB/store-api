using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using StoreApi.Modules.Identity;
using StoreApi.Tests.Infrastructure;

namespace StoreApi.Tests.Integration;

[Collection(ApiCollection.Name)]
public class AuthTests(StoreApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Register_returns_a_token_that_authenticates_the_new_customer()
    {
        var email = $"new_{Guid.NewGuid():N}@test.local";

        var response = await _client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest("New User", email.ToUpperInvariant(), "Password123!"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.Equal(email, auth!.User.Email); // normalized to lowercase
        Assert.Equal(Roles.Customer, auth.User.Role);

        using var me = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        me.Headers.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
        var meResponse = await _client.SendAsync(me);

        Assert.Equal(HttpStatusCode.OK, meResponse.StatusCode);
        Assert.Equal(email, (await meResponse.Content.ReadFromJsonAsync<UserDto>())!.Email);
    }

    [Fact]
    public async Task Register_with_an_existing_email_returns_conflict()
    {
        var request = new RegisterRequest("Dup", $"dup_{Guid.NewGuid():N}@test.local", "Password123!");
        (await _client.PostAsJsonAsync("/api/auth/register", request)).EnsureSuccessStatusCode();

        var second = await _client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Register_with_a_short_password_returns_bad_request()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest("Shorty", $"short_{Guid.NewGuid():N}@test.local", "123"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_with_a_wrong_password_returns_unauthorized()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest(StoreApiFactory.AdminEmail, "WrongPassword!"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Protected_endpoint_without_token_returns_unauthorized()
    {
        var response = await _client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Customer_cannot_access_admin_endpoints()
    {
        var customer = await factory.CreateCustomerClientAsync();

        var response = await customer.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Admin_can_list_users()
    {
        var admin = await factory.CreateAdminClientAsync();

        var users = await admin.GetFromJsonAsync<List<UserDto>>("/api/users");

        Assert.Contains(users!, u => u.Email == StoreApiFactory.AdminEmail && u.Role == Roles.Admin);
    }
}
