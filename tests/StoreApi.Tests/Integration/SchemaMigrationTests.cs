using Dapper;
using Microsoft.Extensions.Logging.Abstractions;
using MySqlConnector;
using StoreApi.Data;
using StoreApi.Tests.Infrastructure;

namespace StoreApi.Tests.Integration;

[Collection(ApiCollection.Name)]
public class SchemaMigrationTests(StoreApiFactory factory)
{
    [Fact]
    public void Embedded_migrations_are_found_in_version_order()
    {
        var versions = SchemaMigrator.LoadMigrations().Select(m => m.Version).ToList();

        Assert.Equal("0001_initial_schema", versions.First());
        Assert.Equal(versions.Order(StringComparer.Ordinal), versions);
        Assert.Equal(versions.Count, versions.Distinct().Count());
    }

    [Fact]
    public async Task Startup_records_every_migration_and_a_second_run_is_a_no_op()
    {
        await using var conn = new MySqlConnection(factory.ConnectionString);
        await conn.OpenAsync();

        var recorded = (await conn.QueryAsync<string>("SELECT version FROM schema_migrations ORDER BY version;")).ToList();
        Assert.Equal(SchemaMigrator.LoadMigrations().Select(m => m.Version), recorded);

        var appliedAgain = await SchemaMigrator.MigrateAsync(conn, NullLogger.Instance);

        Assert.Empty(appliedAgain);
    }
}
