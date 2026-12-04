namespace StoreApi.Modules.Backoffice;

public sealed class OrderStatusBreakdown
{
    public int Pending { get; set; }
    public int Paid { get; set; }
    public int Shipped { get; set; }
    public int Delivered { get; set; }
    public int Cancelled { get; set; }
}

public sealed class TopSellingProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int UnitsSold { get; set; }
    public decimal Revenue { get; set; }
}

public sealed class LowStockProductItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int Stock { get; set; }
}

public sealed record DashboardSummary(
    int TotalProducts,
    int LowStockProducts,
    int TotalCategories,
    int TotalOrders,
    int PendingOrders,
    decimal TotalRevenue,
    int ActiveCoupons,
    int TotalReviews,
    int? TotalUsers,
    OrderStatusBreakdown OrdersByStatus,
    IReadOnlyList<TopSellingProduct> TopProducts,
    IReadOnlyList<LowStockProductItem> LowStockItems);
