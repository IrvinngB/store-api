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

using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    if (args.Contains("--init-db"))
    {
        try
        {
            await initializer.InitializeAsync();

            var backoffice = scope.ServiceProvider.GetRequiredService<BackofficeRepository>();
            var catalog = scope.ServiceProvider.GetRequiredService<CatalogRepository>();
            var identity = scope.ServiceProvider.GetRequiredService<IdentityRepository>();
            var orders = scope.ServiceProvider.GetRequiredService<OrdersRepository>();
            var promotions = scope.ServiceProvider.GetRequiredService<PromotionsRepository>();
            var wishlist = scope.ServiceProvider.GetRequiredService<WishlistRepository>();

            var summary = await backoffice.GetDashboardSummaryAsync(true);
            var allCategories = await catalog.GetCategoriesAsync();
            var allProducts = await catalog.GetProductsAsync();
            var allUsers = await identity.GetUsersAsync();
            var allOrders = await orders.GetOrdersAsync(null);
            var customerOrders = await orders.GetOrdersAsync(allUsers.First().Id);
            var deliveryOrders = await orders.GetDeliveryOrdersAsync();
            var allCoupons = await promotions.GetCouponsAsync();
            var favs = await wishlist.GetWishlistProductsAsync(allUsers.First().Id);

            Console.WriteLine(
                $"Verified all modules OK: {allCategories.Count} categories, {allProducts.Count} products, " +
                $"{allUsers.Count} users, {allOrders.Count} orders ({customerOrders.Count} customer, {deliveryOrders.Count} delivery), " +
                $"{allCoupons.Count} coupons, {favs.Count} wishlist items, revenue=${summary.TotalRevenue} (signed by Irvinng).");
            return;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Database init failed: {ex.Message}");
            Environment.ExitCode = 1;
            return;
        }
    }

    await initializer.InitializeAsync();
}

app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<RequestLoggingMiddleware>();

app.MapBackofficeEndpoints();
app.MapIdentityEndpoints();
app.MapCatalogEndpoints();
app.MapWishlistEndpoints();
app.MapPromotionsEndpoints();
app.MapOrdersEndpoints();

app.Run();

public partial class Program;
