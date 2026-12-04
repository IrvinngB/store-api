using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Options;
using StoreApi.Modules.Identity;

namespace StoreApi.Tests.Unit;

public class JwtOptionsValidationTests
{
    private static List<ValidationResult> Validate(JwtOptions options)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(options, new ValidationContext(options), results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void A_long_enough_key_with_defaults_is_valid()
    {
        Assert.Empty(Validate(new JwtOptions { Key = new string('k', 32) }));
    }

    [Theory]
    [InlineData("", "Jwt:Key is not configured")]
    [InlineData("too-short", "Jwt:Key must be at least 32 characters.")]
    public void Missing_or_short_key_is_rejected(string key, string expectedMessage)
    {
        var error = Assert.Single(Validate(new JwtOptions { Key = key }));
        Assert.StartsWith(expectedMessage, error.ErrorMessage);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1441)]
    public void Expiry_outside_one_minute_to_one_day_is_rejected(int minutes)
    {
        var options = new JwtOptions { Key = new string('k', 32), ExpiresMinutes = minutes };
        Assert.Contains(Validate(options), e => e.MemberNames.Contains(nameof(JwtOptions.ExpiresMinutes)));
    }
}

public class TokenServiceTests
{
    [Fact]
    public void Token_carries_configured_issuer_audience_expiry_and_user_claims()
    {
        var options = new JwtOptions
        {
            Key = new string('k', 32),
            Issuer = "test-issuer",
            Audience = "test-audience",
            ExpiresMinutes = 30,
        };
        var user = new User { Id = 7, Email = "ana@test.local", Name = "Ana", Role = Roles.Manager };

        var (token, expiresAtUtc) = new TokenService(Options.Create(options)).Create(user);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.Equal("test-issuer", jwt.Issuer);
        Assert.Equal("test-audience", Assert.Single(jwt.Audiences));
        Assert.InRange(expiresAtUtc, DateTime.UtcNow.AddMinutes(29), DateTime.UtcNow.AddMinutes(31));
        Assert.Equal("7", jwt.Claims.Single(c => c.Type == "sub").Value);
        Assert.Equal(Roles.Manager, jwt.Claims.Single(c => c.Type == "role").Value);
    }
}
