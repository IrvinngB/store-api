namespace StoreApi.Modules.Orders;

public sealed record OrderItemRequest(int ProductId, int Quantity);

public sealed record CreateOrderRequest(
    string CustomerName,
    string CustomerEmail,
    List<OrderItemRequest> Items,
    string? ShippingAddress = null,
    string? ShippingCity = null,
    string? ShippingPhone = null,
    decimal? ShippingLat = null,
    decimal? ShippingLng = null,
    string? ShippingNotes = null,
    string? PaymentMethod = "card",
    string? CardBrand = null,
    string? CardLast4 = null,
    string? PaymentReference = null,
    string? CouponCode = null);

public sealed record UpdateOrderStatusRequest(string Status);

public sealed record DeliveryActionRequest(string Action);

public sealed class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
}

public sealed class Order
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string Status { get; set; } = "pending";
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public string? CouponCode { get; set; }
    public decimal Total { get; set; }
    public string? ShippingAddress { get; set; }
    public string? ShippingCity { get; set; }
    public string? ShippingPhone { get; set; }
    public decimal? ShippingLat { get; set; }
    public decimal? ShippingLng { get; set; }
    public string? ShippingNotes { get; set; }
    public int? DriverId { get; set; }
    public string? DriverName { get; set; }
    public DateTime? DeliveredAtUtc { get; set; }
    public string PaymentMethod { get; set; } = "card";
    public string? PaymentReference { get; set; }
    public string? CardBrand { get; set; }
    public string? CardLast4 { get; set; }
    public DateTime? PaidAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public List<OrderItem> Items { get; set; } = [];
}
