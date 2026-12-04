using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace StoreApi.Modules.Identity;

/// <summary>
/// Issues signed JWTs for authenticated users. Claims: "sub", "email", "name", "role".
/// </summary>
public sealed class TokenService(IConfiguration configuration)
{
    private readonly string _issuer = configuration["Jwt:Issuer"] ?? "store-api";
    private readonly string _audience = configuration["Jwt:Audience"] ?? "store-frontend";
    private readonly int _expiresMinutes = configuration.GetValue("Jwt:ExpiresMinutes", 120);
    private readonly string _key = configuration["Jwt:Key"]
        ?? throw new InvalidOperationException("Jwt:Key is not configured.");

    public (string Token, DateTime ExpiresAtUtc) Create(User user)
    {
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(_expiresMinutes);
        var claims = new[]
        {
            new Claim("sub", user.Id.ToString()),
            new Claim("email", user.Email),
            new Claim("name", user.Name),
            new Claim("role", user.Role),
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
    }

    public AuthResponse ToAuthResponse(User user)
    {
        var (token, expiresAtUtc) = Create(user);
        return new AuthResponse(token, expiresAtUtc, user.ToDto());
    }
}
