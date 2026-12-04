using System.Security.Claims;
using StoreApi.Modules.Identity;
using StoreApi.Shared.Logging;

namespace StoreApi.Modules.Backoffice;

public static class BackofficeModule
{
    public static IServiceCollection AddBackofficeModule(this IServiceCollection services)
    {
        services.AddScoped<BackofficeRepository>();
        return services;
    }

    public static IEndpointRouteBuilder MapBackofficeEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/health", async (BackofficeRepository repo) =>
        {
            try
            {
                var ok = await repo.CheckHealthAsync();
                return ok
                    ? Results.Ok(new
                    {
                        status = "ok",
                        architecture = "modular-monolith",
                        author = "Irvinng",
                        features = new[] { "rbac-5-roles", "deliveries-map", "request-logs" },
                        database = "connected",
                        timestampUtc = DateTime.UtcNow
                    })
                    : Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
            catch (Exception ex)
            {
                return Results.Problem(detail: ex.Message, statusCode: StatusCodes.Status503ServiceUnavailable);
            }
        });

        app.MapGet("/api/admin/summary", async (ClaimsPrincipal principal, BackofficeRepository repo) =>
            Results.Ok(await repo.GetDashboardSummaryAsync(principal.IsInRole(Roles.Admin))))
            .RequireAuthorization("Staff");

        app.MapGet("/api/admin/logs", (int? minStatus, string? search, RequestLogStore logStore) =>
            Results.Ok(logStore.GetRecent(minStatus, search)))
            .RequireAuthorization("Delivery");

        app.MapDelete("/api/admin/logs", (RequestLogStore logStore) =>
        {
            logStore.Clear();
            return Results.NoContent();
        }).RequireAuthorization("Admin");

        return app;
    }
}
