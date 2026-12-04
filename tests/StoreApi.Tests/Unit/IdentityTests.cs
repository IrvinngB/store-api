using StoreApi.Modules.Identity;

namespace StoreApi.Tests.Unit;

public class UserInputValidationTests
{
    [Fact]
    public void Valid_input_passes()
    {
        Assert.Null(IdentityModule.ValidateUserInput("Ana", "ana@test.local", "Password1"));
    }

    [Theory]
    [InlineData("", "ana@test.local", "Password1", "Name is required.")]
    [InlineData("   ", "ana@test.local", "Password1", "Name is required.")]
    [InlineData("Ana", "", "Password1", "A valid email is required.")]
    [InlineData("Ana", "not-an-email", "Password1", "A valid email is required.")]
    [InlineData("Ana", "ana@test.local", "short", "Password must be at least 8 characters.")]
    public void Invalid_input_returns_the_first_error(string name, string email, string password, string expected)
    {
        Assert.Equal(expected, IdentityModule.ValidateUserInput(name, email, password));
    }

    [Fact]
    public void Email_longer_than_150_characters_is_rejected()
    {
        var email = new string('a', 145) + "@x.com";
        Assert.Equal("A valid email is required.", IdentityModule.ValidateUserInput("Ana", email, "Password1"));
    }
}

public class RolesTests
{
    [Theory]
    [InlineData("admin", true)]
    [InlineData(" Manager ", true)]
    [InlineData("superuser", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValid_accepts_known_roles_ignoring_case_and_whitespace(string? role, bool expected)
    {
        Assert.Equal(expected, Roles.IsValid(role));
    }
}

public class PasswordServiceTests
{
    [Fact]
    public void Hash_verifies_against_the_original_password_only()
    {
        var hash = PasswordService.Hash("Secret123!");

        Assert.NotEqual("Secret123!", hash);
        Assert.True(PasswordService.Verify("Secret123!", hash));
        Assert.False(PasswordService.Verify("secret123!", hash));
    }

    [Fact]
    public void Hashing_the_same_password_twice_uses_different_salts()
    {
        Assert.NotEqual(PasswordService.Hash("Secret123!"), PasswordService.Hash("Secret123!"));
    }
}
