using StoreApi.Data;
using StoreApi.Modules.Backoffice;
using StoreApi.Modules.Catalog;
using StoreApi.Modules.Identity;
using StoreApi.Modules.Orders;
using StoreApi.Modules.Promotions;
using StoreApi.Modules.Wishlist;
using StoreApi.Shared.Database;
using StoreApi.Shared.Logging;

// ============================================================================
// VerdeRaíz StoreApi — Modular Monolith Composition Root
// Architecture & Engineering by Irvinng
// ============================================================================

var builder = WebApplication.CreateBuilder(args);

// Every error response, expected or not, uses RFC 9457 problem details (application/problem+json).
builder.Services.AddProblemDetails();

builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddSingleton<DatabaseInitializer>();
builder.Services.AddSingleton<RequestLogStore>();

builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddCatalogModule();
builder.Services.AddWishlistModule();
builder.Services.AddPromotionsModule();
builder.Services.AddOrdersModule();
builder.Services.AddBackofficeModule();

var app = builder.Build();

var databaseInitializer = app.Services.GetRequiredService<DatabaseInitializer>();

// `dotnet run -- --init-db`: create/migrate/seed the database, then exit without serving.
if (args.Contains("--init-db"))
{
    await databaseInitializer.InitializeAsync();
    app.Logger.LogInformation("Database initialized.");
    return;
}

// Opt-in per environment: on in Development, off by default so production never migrates on boot.
if (app.Configuration.GetValue("Database:InitializeOnStartup", false))
{
    await databaseInitializer.InitializeAsync();
}

// Unhandled exceptions become a 500 problem without internals; empty 401/403/404s get a problem body.
app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<RequestLoggingMiddleware>();
// After authentication (partitions by user) and logging (so 429s are recorded).
app.UseRateLimiter();

app.MapBackofficeEndpoints();
app.MapIdentityEndpoints();
app.MapCatalogEndpoints();
app.MapWishlistEndpoints();
app.MapPromotionsEndpoints();
app.MapOrdersEndpoints();

app.Run();

public partial class Program;
