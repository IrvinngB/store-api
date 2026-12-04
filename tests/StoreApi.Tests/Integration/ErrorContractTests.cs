using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using StoreApi.Modules.Identity;
using StoreApi.Tests.Infrastructure;

namespace StoreApi.Tests.Integration;

/// <summary>
/// Every error the API returns, expected or not, is an RFC 9457 problem details document.
/// </summary>
[Collection(ApiCollection.Name)]
public class ErrorContractTests(StoreApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    private static async Task<ProblemDetails> AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal((int)status, problem!.Status);
        Assert.False(string.IsNullOrEmpty(problem.Title));
        Assert.True(problem.Extensions.ContainsKey("traceId"), "Problems should carry a traceId for log correlation.");
        return problem;
    }

    [Fact]
    public async Task Validation_errors_put_the_message_in_detail()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("", ""));

        var problem = await AssertProblemAsync(response, HttpStatusCode.BadRequest);
        Assert.Equal("Email and password are required.", problem.Detail);
    }

    [Fact]
    public async Task Failed_login_is_a_401_problem()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest(StoreApiFactory.AdminEmail, "WrongPassword!"));

        var problem = await AssertProblemAsync(response, HttpStatusCode.Unauthorized);
        Assert.Equal("Invalid email or password.", problem.Detail);
    }

    [Fact]
    public async Task Missing_resource_without_a_custom_message_still_gets_a_problem_body()
    {
        var response = await _client.GetAsync("/api/products/999999");

        await AssertProblemAsync(response, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Authentication_challenge_gets_a_problem_body()
    {
        var response = await _client.GetAsync("/api/auth/me");

        await AssertProblemAsync(response, HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Unhandled_exceptions_become_a_500_problem_without_internal_details()
    {
        // Correctly signed token that lacks the "sub" claim: CurrentUserId() throws inside the endpoint.
        var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            issuer: "store-api",
            audience: "store-frontend",
            claims: [new Claim("email", "ghost@test.local"), new Claim("role", Roles.Customer)],
            expires: DateTime.UtcNow.AddMinutes(5),
            signingCredentials: new Microsoft.IdentityModel.Tokens.SigningCredentials(
                new JwtOptions { Key = StoreApiFactory.JwtKey }.CreateSigningKey(), "HS256")));

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await _client.SendAsync(request);

        var problem = await AssertProblemAsync(response, HttpStatusCode.InternalServerError);
        var raw = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("Missing sub claim", raw);
        Assert.DoesNotContain("InvalidOperationException", raw);
        Assert.Null(problem.Detail);
    }
}
