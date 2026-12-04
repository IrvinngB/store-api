using System.Net;
using System.Net.Http.Json;
using StoreApi.Modules.Catalog;
using StoreApi.Modules.Orders;
using StoreApi.Tests.Infrastructure;

namespace StoreApi.Tests.Integration;

[Collection(ApiCollection.Name)]
public class OrdersTests(StoreApiFactory factory)
{
    private static CreateOrderRequest Order(params OrderItemRequest[] items) => new(
        CustomerName: "Test Customer",
        CustomerEmail: "customer@test.local",
        Items: [.. items],
        PaymentMethod: "card",
        CardLast4: "4242");

    private static OrderItemRequest Item(int productId, int quantity) => new(productId, quantity);

    private async Task<List<Product>> InStockProductsAsync(decimal maxPrice = decimal.MaxValue)
    {
        var products = await factory.CreateClient().GetFromJsonAsync<List<Product>>("/api/products");
        var matches = products!.Where(p => p.Stock >= 5 && p.Price < maxPrice).ToList();
        Assert.True(matches.Count >= 2, "Seed data should contain at least two products in stock.");
        return matches;
    }

    private async Task<int> StockOfAsync(int productId) =>
        (await factory.CreateClient().GetFromJsonAsync<Product>($"/api/products/{productId}"))!.Stock;

    [Fact]
    public async Task Creating_an_order_without_a_token_returns_unauthorized()
    {
        var product = (await InStockProductsAsync())[0];

        var response = await factory.CreateClient().PostAsJsonAsync("/api/orders", Order(Item(product.Id, 1)));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Order_totals_use_database_prices_and_stock_is_decremented()
    {
        var customer = await factory.CreateCustomerClientAsync();
        var product = (await InStockProductsAsync())[0];
        var stockBefore = await StockOfAsync(product.Id);

        var response = await customer.PostAsJsonAsync("/api/orders", Order(Item(product.Id, 2)));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var order = await response.Content.ReadFromJsonAsync<Order>();
        Assert.Equal(product.Price * 2, order!.Subtotal);
        Assert.Equal(order.Subtotal, order.Total);
        Assert.Equal("paid", order.Status);
        Assert.Equal(stockBefore - 2, await StockOfAsync(product.Id));
    }

    [Fact]
    public async Task Insufficient_stock_rejects_the_whole_order_and_rolls_back_earlier_items()
    {
        var customer = await factory.CreateCustomerClientAsync();
        var products = await InStockProductsAsync();
        var (first, second) = (products[0], products[1]);
        var firstStockBefore = await StockOfAsync(first.Id);
        var secondStockBefore = await StockOfAsync(second.Id);

        var response = await customer.PostAsJsonAsync("/api/orders",
            Order(Item(first.Id, 1), Item(second.Id, secondStockBefore + 1)));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(firstStockBefore, await StockOfAsync(first.Id));
        Assert.Equal(secondStockBefore, await StockOfAsync(second.Id));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public async Task Non_positive_quantities_are_rejected(int quantity)
    {
        var customer = await factory.CreateCustomerClientAsync();
        var product = (await InStockProductsAsync())[0];

        var response = await customer.PostAsJsonAsync("/api/orders", Order(Item(product.Id, quantity)));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Percent_coupon_is_applied_to_the_order_total()
    {
        var customer = await factory.CreateCustomerClientAsync();
        var product = (await InStockProductsAsync())[0];

        var response = await customer.PostAsJsonAsync("/api/orders",
            Order(Item(product.Id, 1)) with { CouponCode = "natural10" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var order = await response.Content.ReadFromJsonAsync<Order>();
        var expectedDiscount = Math.Round(product.Price * 0.10m, 2);
        Assert.Equal("NATURAL10", order!.CouponCode);
        Assert.Equal(expectedDiscount, order.DiscountAmount);
        Assert.Equal(product.Price - expectedDiscount, order.Total);
    }

    [Fact]
    public async Task Coupon_below_its_minimum_order_amount_is_rejected()
    {
        var customer = await factory.CreateCustomerClientAsync();
        var cheap = (await InStockProductsAsync(maxPrice: 60m))[0];

        var response = await customer.PostAsJsonAsync("/api/orders",
            Order(Item(cheap.Id, 1)) with { CouponCode = "TIERRA20" }); // requires $60

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_coupon_is_rejected()
    {
        var customer = await factory.CreateCustomerClientAsync();
        var product = (await InStockProductsAsync())[0];

        var response = await customer.PostAsJsonAsync("/api/orders",
            Order(Item(product.Id, 1)) with { CouponCode = "NOPE" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Cancelling_an_order_restores_stock()
    {
        var customer = await factory.CreateCustomerClientAsync();
        var admin = await factory.CreateAdminClientAsync();
        var product = (await InStockProductsAsync())[0];
        var stockBefore = await StockOfAsync(product.Id);

        var created = await customer.PostAsJsonAsync("/api/orders", Order(Item(product.Id, 3)));
        var order = await created.Content.ReadFromJsonAsync<Order>();
        Assert.Equal(stockBefore - 3, await StockOfAsync(product.Id));

        var cancel = await admin.PatchAsJsonAsync($"/api/orders/{order!.Id}/status",
            new UpdateOrderStatusRequest("cancelled"));

        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        Assert.Equal(stockBefore, await StockOfAsync(product.Id));
    }

    [Fact]
    public async Task Customer_cannot_see_another_customers_order()
    {
        var owner = await factory.CreateCustomerClientAsync();
        var stranger = await factory.CreateCustomerClientAsync();
        var product = (await InStockProductsAsync())[0];

        var created = await owner.PostAsJsonAsync("/api/orders", Order(Item(product.Id, 1)));
        var order = await created.Content.ReadFromJsonAsync<Order>();

        Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync($"/api/orders/{order!.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await stranger.GetAsync($"/api/orders/{order.Id}")).StatusCode);
    }
}
