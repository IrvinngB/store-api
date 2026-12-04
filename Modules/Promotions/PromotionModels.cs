namespace StoreApi.Modules.Promotions;

public sealed class Coupon
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string DiscountType { get; set; } = "percent";
    public decimal DiscountValue { get; set; }
    public decimal MinOrderAmount { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
}

public sealed record CreateCouponRequest(
    string Code,
    string? Description,
    string DiscountType,
    decimal DiscountValue,
    decimal MinOrderAmount,
    bool IsActive = true);

public sealed record UpdateCouponRequest(
    string? Description,
    string DiscountType,
    decimal DiscountValue,
    decimal MinOrderAmount,
    bool IsActive);

public sealed record CouponValidationResult(
    string Code,
    string? Description,
    string DiscountType,
    decimal DiscountValue,
    decimal MinOrderAmount,
    decimal DiscountAmount,
    decimal FinalTotal);
