using System.Security.Claims;
using StoreApi.Modules.Identity;
using StoreApi.Shared.Security;

namespace StoreApi.Modules.Orders;

public static class OrdersModule
{
    public static IServiceCollection AddOrdersModule(this IServiceCollection services)
    {
        services.AddScoped<OrdersRepository>();
        return services;
    }

    public static IEndpointRouteBuilder MapOrdersEndpoints(this IEndpointRouteBuilder app)
    {
        var orders = app.MapGroup("/api/orders").RequireAuthorization();

        orders.MapGet("/", async (ClaimsPrincipal principal, OrdersRepository repo) =>
        {
            // If a driver opens "Mis pedidos", show delivery orders relevant to them alongside any personal orders.
            if (principal.IsInRole(Roles.Driver))
            {
                return Results.Ok(await repo.GetDeliveryOrdersAsync());
            }

            return Results.Ok(await repo.GetOrdersAsync(principal.OrderScope()));
        });

        orders.MapGet("/deliveries", async (OrdersRepository repo) =>
            Results.Ok(await repo.GetDeliveryOrdersAsync()))
            .RequireAuthorization("Delivery");

        orders.MapGet("/{id:int}", async (int id, ClaimsPrincipal principal, OrdersRepository repo) =>
        {
            int? scope = principal.IsDelivery() ? null : principal.CurrentUserId();
            return await repo.GetOrderAsync(id, scope) is { } order
                ? Results.Ok(order)
                : Results.NotFound(new { error = $"Order #{id} was not found." });
        });

        orders.MapPost("/", async (CreateOrderRequest request, ClaimsPrincipal principal, OrdersRepository repo) =>
        {
            var (order, error) = await repo.CreateOrderAsync(request, principal.CurrentUserId());
            if (error is not null)
            {
                return Results.BadRequest(new { error });
            }

            return Results.Created($"/api/orders/{order!.Id}", order);
        });

        orders.MapPost("/{id:int}/cancel", async (int id, ClaimsPrincipal principal, OrdersRepository repo) =>
        {
            var (order, notFound, error) = await repo.CancelOrderAsync(id, principal.CurrentUserId());
            if (notFound)
            {
                return Results.NotFound(new { error = $"Order #{id} was not found." });
            }

            return error is not null ? Results.BadRequest(new { error }) : Results.Ok(order);
        });

        orders.MapPatch("/{id:int}/delivery", async (
            int id,
            DeliveryActionRequest request,
            ClaimsPrincipal principal,
            OrdersRepository repo,
            IdentityRepository identityRepo) =>
        {
            var userId = principal.CurrentUserId();
            var user = await identityRepo.GetUserByIdAsync(userId);
            var driverName = user?.Name ?? principal.CurrentUserName();

            var (order, notFound, error) = await repo.ProcessDeliveryActionAsync(
                id,
                userId,
                driverName,
                principal.IsStaff(),
                request.Action);

            if (notFound)
            {
                return Results.NotFound(new { error = $"Order #{id} was not found." });
            }

            return error is not null ? Results.BadRequest(new { error }) : Results.Ok(order);
        }).RequireAuthorization("Delivery");

        orders.MapPatch("/{id:int}/status", async (int id, UpdateOrderStatusRequest request, OrdersRepository repo) =>
        {
            var (order, notFound, error) = await repo.UpdateOrderStatusAsync(id, request.Status);
            if (notFound)
            {
                return Results.NotFound(new { error = $"Order #{id} was not found." });
            }

            return error is not null ? Results.BadRequest(new { error }) : Results.Ok(order);
        }).RequireAuthorization("Staff");

        orders.MapDelete("/{id:int}", async (int id, OrdersRepository repo) =>
            await repo.DeleteOrderAsync(id)
                ? Results.NoContent()
                : Results.NotFound(new { error = $"Order #{id} was not found." }))
            .RequireAuthorization("Admin");

        return app;
    }
}
