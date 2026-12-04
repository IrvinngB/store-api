using Dapper;
using StoreApi.Shared.Database;

namespace StoreApi.Modules.Backoffice;

public sealed class BackofficeRepository(DbConnectionFactory db)
{
    private sealed class SummaryRow
    {
        public int TotalProducts { get; set; }
        public int LowStockProducts { get; set; }
        public int TotalCategories { get; set; }
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int ActiveCoupons { get; set; }
        public int TotalReviews { get; set; }
        public int? TotalUsers { get; set; }
    }

    public async Task<bool> CheckHealthAsync()
    {
        await using var conn = db.CreateConnection();
        await conn.OpenAsync();
        var result = await conn.ExecuteScalarAsync<int>("SELECT 1;");
        return result == 1;
    }

    public async Task<DashboardSummary> GetDashboardSummaryAsync(bool includeUsers)
    {
        await using var conn = db.CreateConnection();
        const string kpiSql = """
            SELECT
                (SELECT COUNT(*) FROM products) AS TotalProducts,
                (SELECT COUNT(*) FROM products WHERE stock <= 10) AS LowStockProducts,
                (SELECT COUNT(*) FROM categories) AS TotalCategories,
                (SELECT COUNT(*) FROM orders) AS TotalOrders,
                (SELECT COUNT(*) FROM orders WHERE status = 'pending') AS PendingOrders,
                (SELECT COALESCE(SUM(total), 0) FROM orders WHERE status <> 'cancelled') AS TotalRevenue,
                (SELECT COUNT(*) FROM coupons WHERE is_active = 1) AS ActiveCoupons,
                (SELECT COUNT(*) FROM product_reviews) AS TotalReviews,
                CASE WHEN @IncludeUsers THEN (SELECT COUNT(*) FROM users) ELSE NULL END AS TotalUsers;
            """;
        var kpi = await conn.QuerySingleAsync<SummaryRow>(kpiSql, new { IncludeUsers = includeUsers });

        const string statusSql = """
            SELECT
                COUNT(CASE WHEN status = 'pending' THEN 1 END) AS Pending,
                COUNT(CASE WHEN status = 'paid' THEN 1 END) AS Paid,
                COUNT(CASE WHEN status = 'shipped' THEN 1 END) AS Shipped,
                COUNT(CASE WHEN status = 'delivered' THEN 1 END) AS Delivered,
                COUNT(CASE WHEN status = 'cancelled' THEN 1 END) AS Cancelled
            FROM orders;
            """;
        var breakdown = await conn.QuerySingleAsync<OrderStatusBreakdown>(statusSql);

        const string topProductsSql = """
            SELECT oi.product_id AS ProductId,
                   oi.product_name AS ProductName,
                   COALESCE(SUM(oi.quantity), 0) AS UnitsSold,
                   COALESCE(SUM(oi.subtotal), 0) AS Revenue
            FROM order_items oi
            INNER JOIN orders o ON o.id = oi.order_id
            WHERE o.status <> 'cancelled'
            GROUP BY oi.product_id, oi.product_name
            ORDER BY UnitsSold DESC, Revenue DESC
            LIMIT 5;
            """;
        var topProducts = (await conn.QueryAsync<TopSellingProduct>(topProductsSql)).ToList();

        const string lowStockSql = """
            SELECT p.id AS Id,
                   p.name AS Name,
                   p.sku AS Sku,
                   c.name AS CategoryName,
                   p.stock AS Stock
            FROM products p
            INNER JOIN categories c ON c.id = p.category_id
            WHERE p.stock <= 15
            ORDER BY p.stock ASC, p.id ASC
            LIMIT 6;
            """;
        var lowStockItems = (await conn.QueryAsync<LowStockProductItem>(lowStockSql)).ToList();

        return new DashboardSummary(
            kpi.TotalProducts,
            kpi.LowStockProducts,
            kpi.TotalCategories,
            kpi.TotalOrders,
            kpi.PendingOrders,
            kpi.TotalRevenue,
            kpi.ActiveCoupons,
            kpi.TotalReviews,
            kpi.TotalUsers,
            breakdown,
            topProducts,
            lowStockItems);
    }
}
