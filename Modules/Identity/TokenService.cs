using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace StoreApi.Modules.Identity;

/// <summary>
/// Issues signed JWTs for authenticated users. Claims: "sub", "email", "name", "role".
/// </summary>
public sealed class TokenService(IOptions<JwtOptions> options)
{
    private readonly JwtOptions _jwt = options.Value;

    public (string Token, DateTime ExpiresAtUtc) Create(User user)
    {
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(_jwt.ExpiresMinutes);
        var claims = new[]
        {
            new Claim("sub", user.Id.ToString()),
            new Claim("email", user.Email),
            new Claim("name", user.Name),
            new Claim("role", user.Role),
        };

        var credentials = new SigningCredentials(_jwt.CreateSigningKey(), SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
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
