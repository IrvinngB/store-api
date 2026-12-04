using Dapper;
using MySqlConnector;
using StoreApi.Shared.Database;

namespace StoreApi.Modules.Identity;

public sealed class IdentityRepository(DbConnectionFactory db)
{
    private const string UserSelectSql = """
        SELECT id AS Id, email AS Email, name AS Name, password_hash AS PasswordHash,
               role AS Role, phone AS Phone, default_address AS DefaultAddress,
               default_city AS DefaultCity, default_lat AS DefaultLat,
               default_lng AS DefaultLng, created_at_utc AS CreatedAtUtc
        FROM users
        """;

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        await using var conn = db.CreateConnection();
        const string sql = UserSelectSql + " WHERE email = @Email;";
        return await conn.QuerySingleOrDefaultAsync<User>(sql, new { Email = email });
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        await using var conn = db.CreateConnection();
        const string sql = UserSelectSql + " WHERE id = @Id;";
        return await conn.QuerySingleOrDefaultAsync<User>(sql, new { Id = id });
    }

    public async Task<(User? User, string? Error)> CreateUserAsync(
        string name,
        string email,
        string passwordHash,
        string role = Roles.Customer)
    {
        await using var conn = db.CreateConnection();
        try
        {
            const string sql = """
                INSERT INTO users (email, name, password_hash, role)
                VALUES (@Email, @Name, @PasswordHash, @Role);
                SELECT LAST_INSERT_ID();
                """;
            var id = await conn.ExecuteScalarAsync<int>(
                sql,
                new { Email = email, Name = name, PasswordHash = passwordHash, Role = Roles.Normalize(role) });
            return (await GetUserByIdAsync(id), null);
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return (null, "An account with that email already exists.");
        }
    }

    public async Task<IReadOnlyList<UserDto>> GetUsersAsync()
    {
        await using var conn = db.CreateConnection();
        const string sql = UserSelectSql + " ORDER BY id;";
        var rows = await conn.QueryAsync<User>(sql);
        return rows.Select(u => u.ToDto()).ToList();
    }

    public async Task<(UserDto? User, bool NotFound)> UpdateUserRoleAsync(int id, string role)
    {
        await using var conn = db.CreateConnection();
        const string sql = """
            UPDATE users
            SET role = @Role
            WHERE id = @Id;
            """;
        var affected = await conn.ExecuteAsync(sql, new { Id = id, Role = Roles.Normalize(role) });
        if (affected == 0)
        {
            return (null, true);
        }

        var updated = await GetUserByIdAsync(id);
        return updated is null ? (null, true) : (updated.ToDto(), false);
    }

    public async Task<UserDto?> UpdateUserProfileAsync(int id, UpdateProfileRequest request)
    {
        await using var conn = db.CreateConnection();
        const string sql = """
            UPDATE users
            SET name = @Name,
                phone = @Phone,
                default_address = @DefaultAddress,
                default_city = @DefaultCity,
                default_lat = @DefaultLat,
                default_lng = @DefaultLng
            WHERE id = @Id;
            """;
        var affected = await conn.ExecuteAsync(sql, new
        {
            Id = id,
            Name = request.Name.Trim(),
            Phone = NullIfWhiteSpace(request.Phone),
            DefaultAddress = NullIfWhiteSpace(request.DefaultAddress),
            DefaultCity = NullIfWhiteSpace(request.DefaultCity),
            request.DefaultLat,
            request.DefaultLng
        });

        if (affected == 0)
        {
            return null;
        }

        var updated = await GetUserByIdAsync(id);
        return updated?.ToDto();
    }

    public async Task<bool> UpdateUserPasswordAsync(int id, string passwordHash)
    {
        await using var conn = db.CreateConnection();
        var affected = await conn.ExecuteAsync(
            "UPDATE users SET password_hash = @PasswordHash WHERE id = @Id;",
            new { Id = id, PasswordHash = passwordHash });
        return affected > 0;
    }

    private static string? NullIfWhiteSpace(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
