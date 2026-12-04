namespace StoreApi.Modules.Identity;

public static class Roles
{
    public const string Customer = "customer";
    public const string Driver = "driver";
    public const string Support = "support";
    public const string Manager = "manager";
    public const string Admin = "admin";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        Customer, Driver, Support, Manager, Admin
    };

    public static readonly string[] Staff = [Support, Manager, Admin];

    public static readonly string[] Delivery = [Driver, Support, Manager, Admin];

    public static readonly string[] CatalogManagers = [Manager, Admin];

    public static bool IsValid(string? role) =>
        !string.IsNullOrWhiteSpace(role) && All.Contains(role.Trim());

    public static string Normalize(string role) => role.Trim().ToLowerInvariant();
}

public sealed class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = Roles.Customer;
    public string? Phone { get; set; }
    public string? DefaultAddress { get; set; }
    public string? DefaultCity { get; set; }
    public decimal? DefaultLat { get; set; }
    public decimal? DefaultLng { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public UserDto ToDto() =>
        new(Id, Name, Email, Role, CreatedAtUtc, Phone, DefaultAddress, DefaultCity, DefaultLat, DefaultLng);
}

public sealed record RegisterRequest(string Name, string Email, string Password);

public sealed record LoginRequest(string Email, string Password);

public sealed record CreateUserRequest(string Name, string Email, string Password, string Role);

public sealed record UpdateUserRoleRequest(string Role);

public sealed record UpdateProfileRequest(
    string Name,
    string? Phone,
    string? DefaultAddress,
    string? DefaultCity,
    decimal? DefaultLat = null,
    decimal? DefaultLng = null);

public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);

public sealed record UserDto(
    int Id,
    string Name,
    string Email,
    string Role,
    DateTime CreatedAtUtc,
    string? Phone = null,
    string? DefaultAddress = null,
    string? DefaultCity = null,
    decimal? DefaultLat = null,
    decimal? DefaultLng = null);

public sealed record AuthResponse(string Token, DateTime ExpiresAtUtc, UserDto User);
