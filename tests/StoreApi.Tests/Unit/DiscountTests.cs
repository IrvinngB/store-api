using StoreApi.Modules.Promotions;

namespace StoreApi.Tests.Unit;

public class DiscountTests
{
    private static Coupon Percent(decimal value) => new() { DiscountType = "percent", DiscountValue = value };
    private static Coupon Fixed(decimal value) => new() { DiscountType = "fixed", DiscountValue = value };

    // Attributes cannot hold decimal constants, so the cases live in TheoryData to stay exact.
    public static TheoryData<decimal, decimal, decimal> PercentCases => new()
    {
        { 100m, 10m, 10m },
        { 59.99m, 20m, 12m },   // 11.998 rounds to 12.00
        { 33.33m, 10m, 3.33m },
    };

    [Theory]
    [MemberData(nameof(PercentCases))]
    public void Percent_coupon_takes_a_rounded_share_of_the_subtotal(decimal subtotal, decimal percent, decimal expected)
    {
        Assert.Equal(expected, PromotionsRepository.ComputeDiscount(Percent(percent), subtotal));
    }

    [Fact]
    public void Fixed_coupon_subtracts_its_value()
    {
        Assert.Equal(15m, PromotionsRepository.ComputeDiscount(Fixed(15), 80m));
    }

    [Fact]
    public void Discount_never_exceeds_the_subtotal()
    {
        Assert.Equal(5m, PromotionsRepository.ComputeDiscount(Fixed(15), 5m));
        Assert.Equal(40m, PromotionsRepository.ComputeDiscount(Percent(150), 40m));
    }

    [Fact]
    public void Negative_coupon_value_yields_no_discount()
    {
        Assert.Equal(0m, PromotionsRepository.ComputeDiscount(Fixed(-10), 50m));
    }

    [Fact]
    public void Discount_type_is_case_insensitive()
    {
        var coupon = new Coupon { DiscountType = "PERCENT", DiscountValue = 10 };
        Assert.Equal(5m, PromotionsRepository.ComputeDiscount(coupon, 50m));
    }
}
