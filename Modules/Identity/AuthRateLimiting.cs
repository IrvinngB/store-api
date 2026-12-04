using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using StoreApi.Shared.Security;

namespace StoreApi.Modules.Identity;

/// <summary>
/// Limits for the /api/auth endpoints, bound from "RateLimiting:Auth".
/// </summary>
public sealed class AuthRateLimitOptions
{
    public const string SectionName = "RateLimiting:Auth";

    [Range(1, 10_000)]
    public int PermitLimit { get; set; } = 10;

    [Range(1, 3600)]
    public int WindowSeconds { get; set; } = 60;
}

/// <summary>
/// Fixed-window rate limiting for the auth endpoints, to slow down credential stuffing and
/// password guessing. Authenticated callers are partitioned by user id, anonymous ones by IP,
/// so an attacked login form does not lock out users who are already signed in.
/// </summary>
public static class AuthRateLimiting
{
    public const string PolicyName = "auth";

    public static IServiceCollection AddAuthRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<AuthRateLimitOptions>()
            .Bind(configuration.GetSection(AuthRateLimitOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.AddPolicy(PolicyName, context =>
            {
                var limits = context.RequestServices.GetRequiredService<IOptions<AuthRateLimitOptions>>().Value;
                return RateLimitPartition.GetFixedWindowLimiter(PartitionKey(context), _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = limits.PermitLimit,
                    Window = TimeSpan.FromSeconds(limits.WindowSeconds),
                    QueueLimit = 0,
                });
            });

            // Same problem-details shape as every other API error, so the frontend shows the detail as-is.
            options.OnRejected = async (rejected, _) =>
            {
                var httpContext = rejected.HttpContext;
                var detail = "Too many requests. Please try again later.";

                if (rejected.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    var seconds = (int)Math.Ceiling(retryAfter.TotalSeconds);
                    httpContext.Response.Headers.RetryAfter = seconds.ToString(CultureInfo.InvariantCulture);
                    detail = $"Too many requests. Try again in {seconds} seconds.";
                }

                httpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await httpContext.RequestServices.GetRequiredService<IProblemDetailsService>().WriteAsync(new ProblemDetailsContext
                {
                    HttpContext = httpContext,
                    ProblemDetails = { Status = StatusCodes.Status429TooManyRequests, Detail = detail },
                });
            };
        });

        return services;
    }

    // Note: behind a reverse proxy, RemoteIpAddress is the proxy's; enable ForwardedHeaders there.
    private static string PartitionKey(HttpContext context) =>
        context.User.Identity?.IsAuthenticated == true
            ? $"user:{context.User.CurrentUserId()}"
            : $"ip:{context.Connection.RemoteIpAddress}";
}
