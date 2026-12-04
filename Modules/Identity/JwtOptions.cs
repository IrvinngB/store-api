using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace StoreApi.Modules.Identity;

/// <summary>
/// Single source of truth for JWT settings, bound from the "Jwt" configuration section
/// and validated when the app starts.
/// </summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required(ErrorMessage = "Jwt:Key is not configured. Set it in appsettings.Development.json or user-secrets.")]
    [MinLength(32, ErrorMessage = "Jwt:Key must be at least 32 characters.")]
    public string Key { get; set; } = string.Empty;

    [Required]
    public string Issuer { get; set; } = "store-api";

    [Required]
    public string Audience { get; set; } = "store-frontend";

    [Range(1, 1440, ErrorMessage = "Jwt:ExpiresMinutes must be between 1 and 1440.")]
    public int ExpiresMinutes { get; set; } = 120;

    public SymmetricSecurityKey CreateSigningKey() => new(Encoding.UTF8.GetBytes(Key));
}
