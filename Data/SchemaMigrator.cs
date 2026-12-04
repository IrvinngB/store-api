using System.Reflection;
using Dapper;
using MySqlConnector;

namespace StoreApi.Data;

/// <summary>
/// Applies the versioned SQL scripts in Data/Migrations (embedded in the assembly) in filename order,
/// recording each one in schema_migrations so it runs exactly once per database.
/// </summary>
public static class SchemaMigrator
{
    // Matches the LogicalName given to Data/Migrations/*.sql in StoreApi.csproj.
    private const string ResourcePrefix = "migrations/";

    public sealed record Migration(string Version, string Sql);

    public static async Task<IReadOnlyList<string>> MigrateAsync(
        MySqlConnection conn,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        await conn.ExecuteAsync(new CommandDefinition("""
            CREATE TABLE IF NOT EXISTS schema_migrations (
                version VARCHAR(100) PRIMARY KEY,
                applied_at_utc DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
            );
            """, cancellationToken: cancellationToken));

        var applied = (await conn.QueryAsync<string>(
            new CommandDefinition("SELECT version FROM schema_migrations;", cancellationToken: cancellationToken)))
            .ToHashSet(StringComparer.Ordinal);

        var newlyApplied = new List<string>();
        foreach (var migration in LoadMigrations().Where(m => !applied.Contains(m.Version)))
        {
            // MySQL commits DDL implicitly, so a transaction would not make a script atomic.
            // The version is recorded only after the script succeeds; a failed script is retried next run.
            await conn.ExecuteAsync(new CommandDefinition(migration.Sql, cancellationToken: cancellationToken));
            await conn.ExecuteAsync(new CommandDefinition(
                "INSERT INTO schema_migrations (version) VALUES (@Version);",
                new { migration.Version },
                cancellationToken: cancellationToken));

            logger.LogInformation("Applied schema migration {Version}.", migration.Version);
            newlyApplied.Add(migration.Version);
        }

        return newlyApplied;
    }

    public static IReadOnlyList<Migration> LoadMigrations()
    {
        var assembly = typeof(SchemaMigrator).Assembly;
        return assembly.GetManifestResourceNames()
            .Where(name => name.StartsWith(ResourcePrefix, StringComparison.Ordinal) && name.EndsWith(".sql", StringComparison.Ordinal))
            .OrderBy(name => name, StringComparer.Ordinal)
            .Select(name => new Migration(
                Path.GetFileNameWithoutExtension(name[ResourcePrefix.Length..]),
                ReadResource(assembly, name)))
            .ToList();
    }

    private static string ReadResource(Assembly assembly, string name)
    {
        using var stream = assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Embedded migration '{name}' could not be opened.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
