using Dapper;
using StoreApi.Modules.Catalog;
using StoreApi.Modules.Promotions;
using StoreApi.Shared.Database;

namespace StoreApi.Modules.Orders;

public sealed class OrdersRepository(DbConnectionFactory db)
{
    private static readonly HashSet<string> ValidOrderStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "pending", "paid", "shipped", "delivered", "cancelled"
    };

    private static readonly HashSet<string> ValidPaymentMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "card", "transfer", "cash_on_delivery"
    };

    private const string OrderSelectColumns = """
        SELECT id AS Id,
               user_id AS UserId,
               customer_name AS CustomerName,
               customer_email AS CustomerEmail,
               status AS Status,
               subtotal AS Subtotal,
               discount_amount AS DiscountAmount,
               coupon_code AS CouponCode,
               total AS Total,
               shipping_address AS ShippingAddress,
               shipping_city AS ShippingCity,
               shipping_phone AS ShippingPhone,
               shipping_lat AS ShippingLat,
               shipping_lng AS ShippingLng,
               shipping_notes AS ShippingNotes,
               driver_id AS DriverId,
               driver_name AS DriverName,
               delivered_at_utc AS DeliveredAtUtc,
               payment_method AS PaymentMethod,
               payment_reference AS PaymentReference,
               card_brand AS CardBrand,
               card_last4 AS CardLast4,
               paid_at_utc AS PaidAtUtc,
               created_at_utc AS CreatedAtUtc
        FROM orders
        """;

    public async Task<IReadOnlyList<Order>> GetOrdersAsync(int? userId = null)
    {
        await using var conn = db.CreateConnection();
        const string ordersSql = OrderSelectColumns + """
             WHERE (@UserId IS NULL OR user_id = @UserId)
             ORDER BY id DESC;
            """;
        var orders = (await conn.QueryAsync<Order>(ordersSql, new { UserId = userId })).ToList();
        return await HydrateOrderItemsAsync(conn, orders);
    }

    public async Task<IReadOnlyList<Order>> GetDeliveryOrdersAsync()
    {
        await using var conn = db.CreateConnection();
        const string ordersSql = OrderSelectColumns + """
             WHERE status IN ('paid', 'shipped', 'delivered')
                OR (status = 'pending' AND payment_method = 'cash_on_delivery')
             ORDER BY
               CASE status
                 WHEN 'shipped' THEN 1
                 WHEN 'paid' THEN 2
                 WHEN 'pending' THEN 3
                 ELSE 4
               END,
               id DESC;
            """;
        var orders = (await conn.QueryAsync<Order>(ordersSql)).ToList();
        return await HydrateOrderItemsAsync(conn, orders);
    }

    private static async Task<IReadOnlyList<Order>> HydrateOrderItemsAsync(
        MySqlConnector.MySqlConnection conn,
        List<Order> orders)
    {
        if (orders.Count == 0)
        {
            return orders;
        }

        const string itemsSql = """
            SELECT id AS Id,
                   order_id AS OrderId,
                   product_id AS ProductId,
                   product_name AS ProductName,
                   quantity AS Quantity,
                   unit_price AS UnitPrice,
                   subtotal AS Subtotal
            FROM order_items
            WHERE order_id IN @OrderIds
            ORDER BY id;
            """;
        var itemsByOrder = (await conn.QueryAsync<OrderItem>(itemsSql, new { OrderIds = orders.Select(o => o.Id).ToArray() }))
            .GroupBy(i => i.OrderId)
            .ToDictionary(g => g.Key, g => g.ToList());

        foreach (var order in orders)
        {
            if (itemsByOrder.TryGetValue(order.Id, out var items))
            {
                order.Items = items;
            }
        }

        return orders;
    }

    public async Task<Order?> GetOrderAsync(int id, int? userId = null)
    {
        await using var conn = db.CreateConnection();
        const string orderSql = OrderSelectColumns + """
             WHERE id = @Id AND (@UserId IS NULL OR user_id = @UserId);
            """;
        var order = await conn.QuerySingleOrDefaultAsync<Order>(orderSql, new { Id = id, UserId = userId });
        if (order is null)
        {
            return null;
        }

        const string itemsSql = """
            SELECT id AS Id,
                   order_id AS OrderId,
                   product_id AS ProductId,
                   product_name AS ProductName,
                   quantity AS Quantity,
                   unit_price AS UnitPrice,
                   subtotal AS Subtotal
            FROM order_items
            WHERE order_id = @OrderId
            ORDER BY id;
            """;
        order.Items = (await conn.QueryAsync<OrderItem>(itemsSql, new { OrderId = id })).ToList();
        return order;
    }

    public async Task<(Order? Order, string? Error)> CreateOrderAsync(CreateOrderRequest request, int userId)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerName))
        {
            return (null, "CustomerName is required.");
        }

        if (string.IsNullOrWhiteSpace(request.CustomerEmail))
        {
            return (null, "CustomerEmail is required.");
        }

        if (request.Items is null || request.Items.Count == 0)
        {
            return (null, "Order must contain at least one item.");
        }

        var paymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod)
            ? "card"
            : request.PaymentMethod.Trim().ToLowerInvariant();
        if (!ValidPaymentMethods.Contains(paymentMethod))
        {
            return (null, "PaymentMethod must be one of: card, transfer, cash_on_delivery.");
        }

        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var dateStamp = DateTime.UtcNow.ToString("yyyyMMdd");

        string initialStatus;
        string paymentRef;
        string? cardBrand = null;
        string? cardLast4 = null;
        DateTime? paidAtUtc = null;

        if (paymentMethod == "card")
        {
            var last4 = request.CardLast4?.Trim() ?? string.Empty;
            if (last4.Length != 4 || !last4.All(char.IsDigit))
            {
                return (null, "Valid 4-digit card ending is required for online card payment.");
            }
            cardLast4 = last4;
            cardBrand = string.IsNullOrWhiteSpace(request.CardBrand) ? "Visa" : request.CardBrand.Trim();
            paymentRef = $"TXN-{dateStamp}-{suffix}";
            initialStatus = "paid";
            paidAtUtc = DateTime.UtcNow;
        }
        else if (paymentMethod == "transfer")
        {
            var customRef = NullIfWhiteSpace(request.PaymentReference);
            paymentRef = customRef is not null ? $"TRF-{customRef.ToUpperInvariant()}" : $"TRF-{dateStamp}-{suffix}";
            initialStatus = "paid";
            paidAtUtc = DateTime.UtcNow;
        }
        else
        {
            paymentRef = $"COD-{dateStamp}-{suffix}";
            initialStatus = "pending";
        }

        await using var conn = db.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        var resolvedItems = new List<OrderItem>();

        foreach (var item in request.Items)
        {
            if (item.Quantity <= 0)
            {
                await tx.RollbackAsync();
                return (null, $"Quantity for product {item.ProductId} must be greater than zero.");
            }

            const string productSql = """
                SELECT id AS Id, name AS Name, price AS Price, stock AS Stock
                FROM products
                WHERE id = @ProductId
                FOR UPDATE;
                """;
            var product = await conn.QuerySingleOrDefaultAsync<Product>(productSql, new { item.ProductId }, tx);
            if (product is null)
            {
                await tx.RollbackAsync();
                return (null, $"Product {item.ProductId} was not found.");
            }

            const string decrementSql = """
                UPDATE products
                SET stock = stock - @Quantity
                WHERE id = @ProductId AND stock >= @Quantity;
                """;
            var updated = await conn.ExecuteAsync(decrementSql, new { item.ProductId, item.Quantity }, tx);
            if (updated == 0)
            {
                await tx.RollbackAsync();
                return (null, $"Insufficient stock for '{product.Name}' (available: {product.Stock}).");
            }

            resolvedItems.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = item.Quantity,
                UnitPrice = product.Price,
                Subtotal = product.Price * item.Quantity
            });
        }

        var subtotal = resolvedItems.Sum(i => i.Subtotal);
        var discountAmount = 0m;
        string? appliedCouponCode = null;

        if (!string.IsNullOrWhiteSpace(request.CouponCode))
        {
            const string couponSql = """
                SELECT id AS Id, code AS Code, discount_type AS DiscountType,
                       discount_value AS DiscountValue, min_order_amount AS MinOrderAmount,
                       is_active AS IsActive
                FROM coupons
                WHERE code = @Code;
                """;
            var coupon = await conn.QuerySingleOrDefaultAsync<Coupon>(
                couponSql,
                new { Code = request.CouponCode.Trim().ToUpperInvariant() },
                tx);

            if (coupon is null || !coupon.IsActive)
            {
                await tx.RollbackAsync();
                return (null, "Coupon code is invalid or inactive.");
            }

            if (subtotal < coupon.MinOrderAmount)
            {
                await tx.RollbackAsync();
                return (null, $"Coupon '{coupon.Code}' requires a minimum order of ${coupon.MinOrderAmount:0.00}.");
            }

            discountAmount = PromotionsRepository.ComputeDiscount(coupon, subtotal);
            appliedCouponCode = coupon.Code;
        }

        var total = Math.Max(0, subtotal - discountAmount);
        const string insertOrderSql = """
            INSERT INTO orders (
                customer_name, customer_email, status,
                subtotal, discount_amount, coupon_code, total,
                shipping_address, shipping_city, shipping_phone,
                shipping_lat, shipping_lng, shipping_notes,
                payment_method, payment_reference, card_brand, card_last4, paid_at_utc, user_id
            )
            VALUES (
                @CustomerName, @CustomerEmail, @Status,
                @Subtotal, @DiscountAmount, @CouponCode, @Total,
                @ShippingAddress, @ShippingCity, @ShippingPhone,
                @ShippingLat, @ShippingLng, @ShippingNotes,
                @PaymentMethod, @PaymentReference, @CardBrand, @CardLast4, @PaidAtUtc, @UserId
            );
            SELECT LAST_INSERT_ID();
            """;
        var orderId = await conn.ExecuteScalarAsync<int>(insertOrderSql, new
        {
            CustomerName = request.CustomerName.Trim(),
            CustomerEmail = request.CustomerEmail.Trim(),
            Status = initialStatus,
            Subtotal = subtotal,
            DiscountAmount = discountAmount,
            CouponCode = appliedCouponCode,
            Total = total,
            ShippingAddress = NullIfWhiteSpace(request.ShippingAddress),
            ShippingCity = NullIfWhiteSpace(request.ShippingCity),
            ShippingPhone = NullIfWhiteSpace(request.ShippingPhone),
            request.ShippingLat,
            request.ShippingLng,
            ShippingNotes = NullIfWhiteSpace(request.ShippingNotes),
            PaymentMethod = paymentMethod,
            PaymentReference = paymentRef,
            CardBrand = cardBrand,
            CardLast4 = cardLast4,
            PaidAtUtc = paidAtUtc,
            UserId = userId
        }, tx);

        const string insertItemSql = """
            INSERT INTO order_items (order_id, product_id, product_name, quantity, unit_price, subtotal)
            VALUES (@OrderId, @ProductId, @ProductName, @Quantity, @UnitPrice, @Subtotal);
            """;
        foreach (var item in resolvedItems)
        {
            await conn.ExecuteAsync(insertItemSql, new
            {
                OrderId = orderId,
                item.ProductId,
                item.ProductName,
                item.Quantity,
                item.UnitPrice,
                item.Subtotal
            }, tx);
        }

        await tx.CommitAsync();
        return (await GetOrderAsync(orderId), null);
    }

    public async Task<(Order? Order, bool NotFound, string? Error)> UpdateOrderStatusAsync(int id, string status)
    {
        var normalized = status.Trim().ToLowerInvariant();
        if (!ValidOrderStatuses.Contains(normalized))
        {
            return (null, false, "Status must be one of: pending, paid, shipped, delivered, cancelled.");
        }

        await using var conn = db.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        var existingStatus = await conn.QuerySingleOrDefaultAsync<string>(
            "SELECT status FROM orders WHERE id = @Id FOR UPDATE;",
            new { Id = id },
            tx);

        if (existingStatus is null)
        {
            await tx.RollbackAsync();
            return (null, true, null);
        }

        if (existingStatus.Equals("cancelled", StringComparison.OrdinalIgnoreCase) && normalized != "cancelled")
        {
            await tx.RollbackAsync();
            return (null, false, "Cancelled orders cannot be reopened.");
        }

        if (normalized == "cancelled" && !existingStatus.Equals("cancelled", StringComparison.OrdinalIgnoreCase))
        {
            const string itemsSql = "SELECT product_id AS ProductId, quantity AS Quantity FROM order_items WHERE order_id = @Id;";
            var items = await conn.QueryAsync<OrderItem>(itemsSql, new { Id = id }, tx);
            foreach (var item in items)
            {
                await conn.ExecuteAsync(
                    "UPDATE products SET stock = stock + @Quantity WHERE id = @ProductId;",
                    new { item.ProductId, item.Quantity },
                    tx);
            }
        }

        const string updateSql = """
            UPDATE orders
            SET status = @Status,
                paid_at_utc = CASE WHEN @Status IN ('paid', 'shipped', 'delivered') THEN COALESCE(paid_at_utc, UTC_TIMESTAMP()) ELSE paid_at_utc END,
                delivered_at_utc = CASE WHEN @Status = 'delivered' THEN COALESCE(delivered_at_utc, UTC_TIMESTAMP()) ELSE delivered_at_utc END
            WHERE id = @Id;
            """;
        await conn.ExecuteAsync(updateSql, new { Id = id, Status = normalized }, tx);
        await tx.CommitAsync();
        return (await GetOrderAsync(id), false, null);
    }

    public async Task<(Order? Order, bool NotFound, string? Error)> ProcessDeliveryActionAsync(
        int orderId,
        int driverId,
        string driverName,
        bool isStaff,
        string action)
    {
        var normalizedAction = action?.Trim().ToLowerInvariant() ?? string.Empty;
        if (normalizedAction is not ("claim" or "deliver"))
        {
            return (null, false, "Action must be 'claim' or 'deliver'.");
        }

        var order = await GetOrderAsync(orderId);
        if (order is null)
        {
            return (null, true, null);
        }

        if (order.Status.Equals("cancelled", StringComparison.OrdinalIgnoreCase))
        {
            return (null, false, "Cancelled orders cannot be delivered.");
        }

        await using var conn = db.CreateConnection();

        if (normalizedAction == "claim")
        {
            if (order.Status.Equals("delivered", StringComparison.OrdinalIgnoreCase))
            {
                return (null, false, "Order has already been delivered.");
            }

            if (order.DriverId.HasValue && order.DriverId.Value != driverId && !isStaff)
            {
                return (null, false, $"Order is already assigned to {order.DriverName}.");
            }

            await conn.ExecuteAsync(
                """
                UPDATE orders
                SET driver_id = @DriverId,
                    driver_name = @DriverName,
                    status = 'shipped'
                WHERE id = @Id;
                """,
                new { Id = orderId, DriverId = driverId, DriverName = driverName });
        }
        else
        {
            if (order.DriverId.HasValue && order.DriverId.Value != driverId && !isStaff)
            {
                return (null, false, "Only the assigned driver or staff can mark this order as delivered.");
            }

            await conn.ExecuteAsync(
                """
                UPDATE orders
                SET driver_id = COALESCE(driver_id, @DriverId),
                    driver_name = COALESCE(driver_name, @DriverName),
                    status = 'delivered',
                    paid_at_utc = COALESCE(paid_at_utc, UTC_TIMESTAMP()),
                    delivered_at_utc = UTC_TIMESTAMP()
                WHERE id = @Id;
                """,
                new { Id = orderId, DriverId = driverId, DriverName = driverName });
        }

        return (await GetOrderAsync(orderId), false, null);
    }

    public async Task<(Order? Order, bool NotFound, string? Error)> CancelOrderAsync(int id, int userId)
    {
        var order = await GetOrderAsync(id, userId);
        if (order is null)
        {
            return (null, true, null);
        }

        if (!order.Status.Equals("pending", StringComparison.OrdinalIgnoreCase))
        {
            return (null, false, "Only pending orders can be cancelled.");
        }

        return await UpdateOrderStatusAsync(id, "cancelled");
    }

    public async Task<bool> DeleteOrderAsync(int id)
    {
        await using var conn = db.CreateConnection();
        var affected = await conn.ExecuteAsync("DELETE FROM orders WHERE id = @Id;", new { Id = id });
        return affected > 0;
    }

    private static string? NullIfWhiteSpace(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
