using System.Diagnostics;

namespace StoreApi.Shared.Logging;

public sealed class RequestLoggingMiddleware(
    RequestDelegate next,
    RequestLogStore logStore,
    ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "/";
        var query = context.Request.QueryString.HasValue ? context.Request.QueryString.Value : string.Empty;
        var fullPath = path + query;
        var method = context.Request.Method;

        var sw = Stopwatch.StartNew();
        try
        {
            await next(context);
            sw.Stop();

            RecordAndLog(context, method, fullPath, context.Response.StatusCode, sw.ElapsedMilliseconds, null);
        }
        catch (Exception ex)
        {
            sw.Stop();
            RecordAndLog(context, method, fullPath, StatusCodes.Status500InternalServerError, sw.ElapsedMilliseconds, ex.Message);
            throw;
        }
    }

    private void RecordAndLog(
        HttpContext context,
        string method,
        string fullPath,
        int statusCode,
        long elapsedMs,
        string? exceptionNote)
    {
        if (fullPath.StartsWith("/api/admin/logs", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var userEmail = context.User?.FindFirst("email")?.Value;
        var userRole = context.User?.FindFirst("role")?.Value;
        var note = exceptionNote ?? (statusCode == 404 ? "Endpoint or resource not found" : null);

        logStore.Record(method, fullPath, statusCode, elapsedMs, userEmail, userRole, note);

        if (statusCode >= 500)
        {
            logger.LogError(
                "HTTP {Method} {Path} -> {StatusCode} ({ElapsedMs} ms) [user={User} role={Role}] {Note}",
                method, fullPath, statusCode, elapsedMs, userEmail ?? "anon", userRole ?? "-", note ?? "");
        }
        else if (statusCode >= 400)
        {
            logger.LogWarning(
                "HTTP {Method} {Path} -> {StatusCode} ({ElapsedMs} ms) [user={User} role={Role}] {Note}",
                method, fullPath, statusCode, elapsedMs, userEmail ?? "anon", userRole ?? "-", note ?? "");
        }
        else
        {
            logger.LogInformation(
                "HTTP {Method} {Path} -> {StatusCode} ({ElapsedMs} ms) [user={User} role={Role}]",
                method, fullPath, statusCode, elapsedMs, userEmail ?? "anon", userRole ?? "-");
        }
    }
}
