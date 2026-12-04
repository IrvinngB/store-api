using StoreApi.Shared.Http;

namespace StoreApi.Modules.Promotions;

public static class PromotionsModule
{
    public static IServiceCollection AddPromotionsModule(this IServiceCollection services)
    {
        services.AddScoped<PromotionsRepository>();
        return services;
    }

    public static IEndpointRouteBuilder MapPromotionsEndpoints(this IEndpointRouteBuilder app)
    {
        var coupons = app.MapGroup("/api/coupons");

        coupons.MapGet("/validate", async (string code, decimal subtotal, PromotionsRepository repo) =>
        {
            var (result, error) = await repo.ValidateCouponAsync(code, subtotal);
            return error is not null ? ApiProblem.BadRequest(error) : Results.Ok(result);
        }).RequireAuthorization();

        coupons.MapGet("/", async (PromotionsRepository repo) =>
            Results.Ok(await repo.GetCouponsAsync())).RequireAuthorization("CatalogManager");

        coupons.MapPost("/", async (CreateCouponRequest request, PromotionsRepository repo) =>
        {
            var (created, error) = await repo.CreateCouponAsync(request);
            return error is not null
                ? ApiProblem.BadRequest(error)
                : Results.Created($"/api/coupons/{created!.Id}", created);
        }).RequireAuthorization("CatalogManager");

        coupons.MapPut("/{id:int}", async (int id, UpdateCouponRequest request, PromotionsRepository repo) =>
        {
            var (updated, notFound, error) = await repo.UpdateCouponAsync(id, request);
            if (notFound)
            {
                return Results.NotFound();
            }

            return error is not null ? ApiProblem.BadRequest(error) : Results.Ok(updated);
        }).RequireAuthorization("CatalogManager");

        coupons.MapDelete("/{id:int}", async (int id, PromotionsRepository repo) =>
            await repo.DeleteCouponAsync(id) ? Results.NoContent() : Results.NotFound()).RequireAuthorization("Admin");

        return app;
    }
}
