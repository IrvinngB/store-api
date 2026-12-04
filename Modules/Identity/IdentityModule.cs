using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StoreApi.Shared.Security;

namespace StoreApi.Modules.Identity;

public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        // Configure the bearer handler from the validated JwtOptions instead of reading raw config here.
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;
                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = jwt.CreateSigningKey(),
                    ValidateLifetime = true,
                    NameClaimType = "name",
                    RoleClaimType = "role",
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("Delivery", policy => policy.RequireRole(Roles.Delivery));
            options.AddPolicy("Staff", policy => policy.RequireRole(Roles.Staff));
            options.AddPolicy("CatalogManager", policy => policy.RequireRole(Roles.CatalogManagers));
            options.AddPolicy("Admin", policy => policy.RequireRole(Roles.Admin));
        });

        services.AddAuthRateLimiting(configuration);
        services.AddSingleton<TokenService>();
        services.AddScoped<IdentityRepository>();
        return services;
    }

    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder app)
    {
        var auth = app.MapGroup("/api/auth").RequireRateLimiting(AuthRateLimiting.PolicyName);

        auth.MapPost("/register", async (RegisterRequest request, IdentityRepository repo, TokenService tokens) =>
        {
            var validationError = ValidateUserInput(request.Name, request.Email, request.Password);
            if (validationError is not null)
            {
                return Results.BadRequest(new { error = validationError });
            }

            var (user, error) = await repo.CreateUserAsync(
                request.Name.Trim(),
                request.Email.Trim().ToLowerInvariant(),
                PasswordService.Hash(request.Password),
                Roles.Customer);

            if (error is not null)
            {
                return Results.Conflict(new { error });
            }

            return Results.Created("/api/auth/me", tokens.ToAuthResponse(user!));
        });

        auth.MapPost("/login", async (LoginRequest request, IdentityRepository repo, TokenService tokens) =>
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return Results.BadRequest(new { error = "Email and password are required." });
            }

            var user = await repo.GetUserByEmailAsync(request.Email.Trim().ToLowerInvariant());
            if (user is null || !PasswordService.Verify(request.Password, user.PasswordHash))
            {
                return Results.Json(new { error = "Invalid email or password." }, statusCode: StatusCodes.Status401Unauthorized);
            }

            return Results.Ok(tokens.ToAuthResponse(user));
        });

        auth.MapGet("/me", async (ClaimsPrincipal principal, IdentityRepository repo) =>
        {
            var user = await repo.GetUserByIdAsync(principal.CurrentUserId());
            return user is null ? Results.NotFound() : Results.Ok(user.ToDto());
        }).RequireAuthorization();

        auth.MapPut("/profile", async (UpdateProfileRequest request, ClaimsPrincipal principal, IdentityRepository repo) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Results.BadRequest(new { error = "Name is required." });
            }

            var updated = await repo.UpdateUserProfileAsync(principal.CurrentUserId(), request);
            return updated is null ? Results.NotFound() : Results.Ok(updated);
        }).RequireAuthorization();

        auth.MapPost("/change-password", async (ChangePasswordRequest request, ClaimsPrincipal principal, IdentityRepository repo) =>
        {
            if (string.IsNullOrEmpty(request.CurrentPassword) || string.IsNullOrEmpty(request.NewPassword))
            {
                return Results.BadRequest(new { error = "Current and new password are required." });
            }

            if (request.NewPassword.Length < 8)
            {
                return Results.BadRequest(new { error = "New password must be at least 8 characters." });
            }

            var user = await repo.GetUserByIdAsync(principal.CurrentUserId());
            if (user is null)
            {
                return Results.NotFound();
            }

            if (!PasswordService.Verify(request.CurrentPassword, user.PasswordHash))
            {
                return Results.BadRequest(new { error = "Current password is incorrect." });
            }

            await repo.UpdateUserPasswordAsync(user.Id, PasswordService.Hash(request.NewPassword));
            return Results.Ok(new { message = "Password updated." });
        }).RequireAuthorization();

        var users = app.MapGroup("/api/users").RequireAuthorization("Admin");

        users.MapGet("/", async (IdentityRepository repo) => Results.Ok(await repo.GetUsersAsync()));

        users.MapPost("/", async (CreateUserRequest request, IdentityRepository repo) =>
        {
            var validationError = ValidateUserInput(request.Name, request.Email, request.Password);
            if (validationError is not null)
            {
                return Results.BadRequest(new { error = validationError });
            }

            if (!Roles.IsValid(request.Role))
            {
                return Results.BadRequest(new { error = $"Role must be one of: {string.Join(", ", Roles.All)}." });
            }

            var (user, error) = await repo.CreateUserAsync(
                request.Name.Trim(),
                request.Email.Trim().ToLowerInvariant(),
                PasswordService.Hash(request.Password),
                request.Role);

            if (error is not null)
            {
                return Results.Conflict(new { error });
            }

            return Results.Created($"/api/users/{user!.Id}", user.ToDto());
        });

        users.MapPatch("/{id:int}/role", async (int id, UpdateUserRoleRequest request, ClaimsPrincipal principal, IdentityRepository repo) =>
        {
            if (!Roles.IsValid(request.Role))
            {
                return Results.BadRequest(new { error = $"Role must be one of: {string.Join(", ", Roles.All)}." });
            }

            var normalizedRole = Roles.Normalize(request.Role);
            if (id == principal.CurrentUserId() && normalizedRole != Roles.Admin)
            {
                return Results.BadRequest(new { error = "You cannot remove your own admin role." });
            }

            var (updated, notFound) = await repo.UpdateUserRoleAsync(id, normalizedRole);
            return notFound ? Results.NotFound() : Results.Ok(updated);
        });

        return app;
    }

    public static string? ValidateUserInput(string name, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "Name is required.";
        }

        var trimmedEmail = email?.Trim() ?? string.Empty;
        if (trimmedEmail.Length is 0 or > 150 || !trimmedEmail.Contains('@'))
        {
            return "A valid email is required.";
        }

        if (string.IsNullOrEmpty(password) || password.Length < 8)
        {
            return "Password must be at least 8 characters.";
        }

        return null;
    }
}
