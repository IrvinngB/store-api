using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using MySqlConnector;
using StoreApi.Modules.Identity;

namespace StoreApi.Tests.Infrastructure;

/// <summary>
/// Boots the real API against a throwaway MySQL database that is created on startup
/// (by DatabaseInitializer) and dropped when the test run ends.
/// Override the server with the STOREAPI_TEST_MYSQL environment variable.
/// </summary>
public sealed class StoreApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string DefaultServer = "Server=127.0.0.1;Port=3306;User=root;Password=root;";

    public const string JwtKey = "test-signing-key-that-is-at-least-32-characters-long";

    public const string AdminEmail = "admin@store.local";
    // Deliberately different from the demo values, so a passing admin login proves config is honored.
    public const string AdminPassword = "Test-admin-password-1";

    private readonly string _connectionString;

    public string ConnectionString => _connectionString;

    public StoreApiFactory()
    {
        var server = Environment.GetEnvironmentVariable("STOREAPI_TEST_MYSQL") ?? DefaultServer;
        _connectionString = new MySqlConnectionStringBuilder(server)
        {
            Database = $"store_test_{Guid.NewGuid():N}"[..24],
        }.ConnectionString;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // "Testing" keeps appsettings.Development.json (local secrets) out of the run.
        builder.UseEnvironment("Testing");

        // UseSetting feeds host configuration, which Program reads while registering services.
        builder.UseSetting("ConnectionStrings:DefaultConnection", _connectionString);
        builder.UseSetting("Jwt:Key", JwtKey);
        builder.UseSetting("Database:InitializeOnStartup", "true");
        builder.UseSetting("Seed:AdminPassword", AdminPassword);
        builder.UseSetting("Seed:DemoPassword", "Demo-test-password-1");
        builder.UseSetting("Logging:LogLevel:Default", "Warning");

        // TestServer requests share one anonymous partition; RateLimitTests lowers this on purpose.
        builder.UseSetting("RateLimiting:Auth:PermitLimit", "10000");
    }

    public Task InitializeAsync()
    {
        // Touching Server starts the host, which runs DatabaseInitializer once for the whole collection.
        _ = Server;
        return Task.CompletedTask;
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await DisposeAsync();

        var builder = new MySqlConnectionStringBuilder(_connectionString);
        var database = builder.Database;
        builder.Database = string.Empty;

        await using var conn = new MySqlConnection(builder.ConnectionString);
        await conn.OpenAsync();
        await using var cmd = new MySqlCommand($"DROP DATABASE IF EXISTS `{database}`;", conn);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<HttpClient> CreateCustomerClientAsync()
    {
        var email = $"customer_{Guid.NewGuid():N}@test.local";
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest("Test Customer", email, "Password123!"));
        response.EnsureSuccessStatusCode();

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);
        return client;
    }

    public async Task<HttpClient> CreateAdminClientAsync()
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(AdminEmail, AdminPassword));
        response.EnsureSuccessStatusCode();

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);
        return client;
    }
}

/// <summary>
/// All integration tests share one database and run sequentially, so stock assertions don't race.
/// </summary>
[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<StoreApiFactory>
{
    public const string Name = "Api";
}
