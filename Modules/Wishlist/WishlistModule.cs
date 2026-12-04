using System.Security.Claims;
using StoreApi.Shared.Security;

namespace StoreApi.Modules.Wishlist;

public static class WishlistModule
{
    public static IServiceCollection AddWishlistModule(this IServiceCollection services)
    {
        services.AddScoped<WishlistRepository>();
        return services;
    }

    public static IEndpointRouteBuilder MapWishlistEndpoints(this IEndpointRouteBuilder app)
    {
        var wishlist = app.MapGroup("/api/wishlist").RequireAuthorization();

        wishlist.MapGet("/", async (ClaimsPrincipal principal, WishlistRepository repo) =>
            Results.Ok(await repo.GetWishlistProductsAsync(principal.CurrentUserId())));

        wishlist.MapPost("/{productId:int}", async (int productId, ClaimsPrincipal principal, WishlistRepository repo) =>
        {
            var ok = await repo.AddToWishlistAsync(principal.CurrentUserId(), productId);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        wishlist.MapDelete("/{productId:int}", async (int productId, ClaimsPrincipal principal, WishlistRepository repo) =>
        {
            await repo.RemoveFromWishlistAsync(principal.CurrentUserId(), productId);
            return Results.NoContent();
        });

        return app;
    }
}
