using System.Security.Claims;
using StoreApi.Modules.Identity;
using StoreApi.Shared.Security;

namespace StoreApi.Modules.Catalog;

public static class CatalogModule
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection services)
    {
        services.AddScoped<CatalogRepository>();
        return services;
    }

    public static IEndpointRouteBuilder MapCatalogEndpoints(this IEndpointRouteBuilder app)
    {
        var categories = app.MapGroup("/api/categories");

        categories.MapGet("/", async (CatalogRepository repo) => Results.Ok(await repo.GetCategoriesAsync()));

        categories.MapGet("/{id:int}", async (int id, CatalogRepository repo) =>
            await repo.GetCategoryAsync(id) is { } category ? Results.Ok(category) : Results.NotFound());

        categories.MapPost("/", async (CreateCategoryRequest request, CatalogRepository repo) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Results.BadRequest(new { error = "Name is required." });
            }

            var (created, error) = await repo.CreateCategoryAsync(request);
            if (error is not null)
            {
                return Results.Conflict(new { error });
            }

            return Results.Created($"/api/categories/{created!.Id}", created);
        }).RequireAuthorization("CatalogManager");

        categories.MapPut("/{id:int}", async (int id, UpdateCategoryRequest request, CatalogRepository repo) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Results.BadRequest(new { error = "Name is required." });
            }

            var (updated, notFound, error) = await repo.UpdateCategoryAsync(id, request);
            if (notFound)
            {
                return Results.NotFound();
            }

            return error is not null ? Results.Conflict(new { error }) : Results.Ok(updated);
        }).RequireAuthorization("CatalogManager");

        categories.MapDelete("/{id:int}", async (int id, CatalogRepository repo) =>
        {
            var (deleted, error) = await repo.DeleteCategoryAsync(id);
            if (error is not null)
            {
                return Results.Conflict(new { error });
            }

            return deleted ? Results.NoContent() : Results.NotFound();
        }).RequireAuthorization("Admin");

        var products = app.MapGroup("/api/products");

        products.MapGet("/", async (CatalogRepository repo, int? categoryId, string? search, bool? featured) =>
            Results.Ok(await repo.GetProductsAsync(categoryId, search, featured)));

        products.MapGet("/{id:int}", async (int id, CatalogRepository repo) =>
            await repo.GetProductAsync(id) is { } product ? Results.Ok(product) : Results.NotFound());

        products.MapPost("/", async (CreateProductRequest request, CatalogRepository repo) =>
        {
            var validationError = ValidateProductInput(request.CategoryId, request.Name, request.Sku, request.Price, request.Stock);
            if (validationError is not null)
            {
                return Results.BadRequest(new { error = validationError });
            }

            var (created, error) = await repo.CreateProductAsync(request);
            if (error is not null)
            {
                return Results.BadRequest(new { error });
            }

            return Results.Created($"/api/products/{created!.Id}", created);
        }).RequireAuthorization("CatalogManager");

        products.MapPut("/{id:int}", async (int id, UpdateProductRequest request, CatalogRepository repo) =>
        {
            var validationError = ValidateProductInput(request.CategoryId, request.Name, request.Sku, request.Price, request.Stock);
            if (validationError is not null)
            {
                return Results.BadRequest(new { error = validationError });
            }

            var (updated, notFound, error) = await repo.UpdateProductAsync(id, request);
            if (notFound)
            {
                return Results.NotFound();
            }

            return error is not null ? Results.BadRequest(new { error }) : Results.Ok(updated);
        }).RequireAuthorization("CatalogManager");

        products.MapDelete("/{id:int}", async (int id, CatalogRepository repo) =>
        {
            var (deleted, error) = await repo.DeleteProductAsync(id);
            if (error is not null)
            {
                return Results.Conflict(new { error });
            }

            return deleted ? Results.NoContent() : Results.NotFound();
        }).RequireAuthorization("Admin");

        products.MapGet("/{id:int}/reviews", async (int id, CatalogRepository repo) =>
            Results.Ok(await repo.GetProductReviewsAsync(id)));

        products.MapPost("/{id:int}/reviews", async (int id, CreateReviewRequest request, ClaimsPrincipal principal, CatalogRepository catalogRepo, IdentityRepository identityRepo) =>
        {
            var user = await identityRepo.GetUserByIdAsync(principal.CurrentUserId());
            if (user is null)
            {
                return Results.Unauthorized();
            }

            var (review, notFound, error) = await catalogRepo.UpsertProductReviewAsync(id, user.Id, user.Name, request);
            if (notFound)
            {
                return Results.NotFound();
            }

            return error is not null ? Results.BadRequest(new { error }) : Results.Ok(review);
        }).RequireAuthorization();

        products.MapDelete("/{id:int}/reviews/{reviewId:int}", async (int id, int reviewId, ClaimsPrincipal principal, CatalogRepository repo) =>
        {
            int? restrictToUserId = principal.IsStaff() ? null : principal.CurrentUserId();
            var deleted = await repo.DeleteProductReviewAsync(id, reviewId, restrictToUserId);
            return deleted ? Results.NoContent() : Results.NotFound();
        }).RequireAuthorization();

        return app;
    }

    private static string? ValidateProductInput(int categoryId, string name, string sku, decimal price, int stock)
    {
        if (categoryId <= 0)
        {
            return "CategoryId must be greater than zero.";
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return "Name is required.";
        }

        if (string.IsNullOrWhiteSpace(sku))
        {
            return "Sku is required.";
        }

        if (price <= 0)
        {
            return "Price must be greater than zero.";
        }

        if (stock < 0)
        {
            return "Stock cannot be negative.";
        }

        return null;
    }
}
