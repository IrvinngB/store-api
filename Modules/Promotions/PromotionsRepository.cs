using Dapper;
using MySqlConnector;
using StoreApi.Shared.Database;

namespace StoreApi.Modules.Promotions;

public sealed class PromotionsRepository(DbConnectionFactory db)
{
    private static readonly HashSet<string> ValidDiscountTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "percent", "fixed"
    };

    public async Task<IReadOnlyList<Coupon>> GetCouponsAsync()
    {
        await using var conn = db.CreateConnection();
        const string sql = """
            SELECT id AS Id,
                   code AS Code,
                   description AS Description,
                   discount_type AS DiscountType,
                   discount_value AS DiscountValue,
                   min_order_amount AS MinOrderAmount,
                   is_active AS IsActive,
                   created_at_utc AS CreatedAtUtc
            FROM coupons
            ORDER BY id DESC;
            """;
        var rows = await conn.QueryAsync<Coupon>(sql);
        return rows.ToList();
    }

    public async Task<Coupon?> GetCouponByIdAsync(int id)
    {
        await using var conn = db.CreateConnection();
        const string sql = """
            SELECT id AS Id,
                   code AS Code,
                   description AS Description,
                   discount_type AS DiscountType,
                   discount_value AS DiscountValue,
                   min_order_amount AS MinOrderAmount,
                   is_active AS IsActive,
                   created_at_utc AS CreatedAtUtc
            FROM coupons
            WHERE id = @Id;
            """;
        return await conn.QuerySingleOrDefaultAsync<Coupon>(sql, new { Id = id });
    }

    public async Task<Coupon?> GetCouponByCodeAsync(string code)
    {
        await using var conn = db.CreateConnection();
        const string sql = """
            SELECT id AS Id,
                   code AS Code,
                   description AS Description,
                   discount_type AS DiscountType,
                   discount_value AS DiscountValue,
                   min_order_amount AS MinOrderAmount,
                   is_active AS IsActive,
                   created_at_utc AS CreatedAtUtc
            FROM coupons
            WHERE code = @Code;
            """;
        return await conn.QuerySingleOrDefaultAsync<Coupon>(sql, new { Code = code.Trim().ToUpperInvariant() });
    }

    public async Task<(CouponValidationResult? Result, string? Error)> ValidateCouponAsync(string code, decimal subtotal)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return (null, "Coupon code is required.");
        }

        var coupon = await GetCouponByCodeAsync(code);
        if (coupon is null || !coupon.IsActive)
        {
            return (null, "Coupon code is invalid or inactive.");
        }

        if (subtotal < coupon.MinOrderAmount)
        {
            return (null, $"Coupon '{coupon.Code}' requires a minimum order of ${coupon.MinOrderAmount:0.00}.");
        }

        var discount = ComputeDiscount(coupon, subtotal);
        return (new CouponValidationResult(
            coupon.Code,
            coupon.Description,
            coupon.DiscountType,
            coupon.DiscountValue,
            coupon.MinOrderAmount,
            discount,
            Math.Max(0, subtotal - discount)), null);
    }

    public async Task<(Coupon? Coupon, string? Error)> CreateCouponAsync(CreateCouponRequest request)
    {
        var validationError = ValidateCouponFields(request.Code, request.DiscountType, request.DiscountValue, request.MinOrderAmount);
        if (validationError is not null)
        {
            return (null, validationError);
        }

        await using var conn = db.CreateConnection();
        try
        {
            const string sql = """
                INSERT INTO coupons (code, description, discount_type, discount_value, min_order_amount, is_active)
                VALUES (@Code, @Description, @DiscountType, @DiscountValue, @MinOrderAmount, @IsActive);
                SELECT LAST_INSERT_ID();
                """;
            var id = await conn.ExecuteScalarAsync<int>(sql, new
            {
                Code = request.Code.Trim().ToUpperInvariant(),
                Description = NullIfWhiteSpace(request.Description),
                DiscountType = request.DiscountType.Trim().ToLowerInvariant(),
                request.DiscountValue,
                request.MinOrderAmount,
                request.IsActive
            });
            return (await GetCouponByIdAsync(id), null);
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return (null, $"Coupon '{request.Code.Trim().ToUpperInvariant()}' already exists.");
        }
    }

    public async Task<(Coupon? Coupon, bool NotFound, string? Error)> UpdateCouponAsync(int id, UpdateCouponRequest request)
    {
        var validationError = ValidateCouponFields("VALID", request.DiscountType, request.DiscountValue, request.MinOrderAmount);
        if (validationError is not null)
        {
            return (null, false, validationError);
        }

        await using var conn = db.CreateConnection();
        const string sql = """
            UPDATE coupons
            SET description = @Description,
                discount_type = @DiscountType,
                discount_value = @DiscountValue,
                min_order_amount = @MinOrderAmount,
                is_active = @IsActive
            WHERE id = @Id;
            """;
        var affected = await conn.ExecuteAsync(sql, new
        {
            Id = id,
            Description = NullIfWhiteSpace(request.Description),
            DiscountType = request.DiscountType.Trim().ToLowerInvariant(),
            request.DiscountValue,
            request.MinOrderAmount,
            request.IsActive
        });

        if (affected == 0)
        {
            return (null, true, null);
        }

        return (await GetCouponByIdAsync(id), false, null);
    }

    public async Task<bool> DeleteCouponAsync(int id)
    {
        await using var conn = db.CreateConnection();
        var affected = await conn.ExecuteAsync("DELETE FROM coupons WHERE id = @Id;", new { Id = id });
        return affected > 0;
    }

    public static decimal ComputeDiscount(Coupon coupon, decimal subtotal)
    {
        var raw = coupon.DiscountType.Equals("percent", StringComparison.OrdinalIgnoreCase)
            ? Math.Round(subtotal * (coupon.DiscountValue / 100m), 2)
            : coupon.DiscountValue;
        return Math.Min(subtotal, Math.Max(0, raw));
    }

    private static string? ValidateCouponFields(string code, string discountType, decimal discountValue, decimal minOrderAmount)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return "Coupon code is required.";
        }

        if (string.IsNullOrWhiteSpace(discountType) || !ValidDiscountTypes.Contains(discountType.Trim()))
        {
            return "DiscountType must be 'percent' or 'fixed'.";
        }

        if (discountValue <= 0)
        {
            return "DiscountValue must be greater than zero.";
        }

        if (discountType.Trim().Equals("percent", StringComparison.OrdinalIgnoreCase) && discountValue > 100)
        {
            return "Percent discount cannot exceed 100%.";
        }

        if (minOrderAmount < 0)
        {
            return "MinOrderAmount cannot be negative.";
        }

        return null;
    }

    private static string? NullIfWhiteSpace(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
