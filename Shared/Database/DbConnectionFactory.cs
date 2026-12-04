using MySqlConnector;

namespace StoreApi.Shared.Database;

/// <summary>
/// Central MySQL connection factory shared across bounded modules in the modular monolith.
/// Crafted by Irvinng.
/// </summary>
public sealed class DbConnectionFactory(IConfiguration configuration)
{
    public string ConnectionString { get; } = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");

    public MySqlConnection CreateConnection() => new(ConnectionString);
}
