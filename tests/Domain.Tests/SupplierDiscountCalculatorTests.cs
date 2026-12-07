using ContextTaxLab.Domain;

namespace ContextTaxLab.Tests.Domain;

public sealed class SupplierDiscountCalculatorTests
{
    private readonly SupplierDiscountCalculator _calculator = new();

    [Theory]
    [InlineData(0, 0.0)]
    [InlineData(99, 0.0)]
    [InlineData(100, 0.05)]
    [InlineData(500, 0.05)]
    [InlineData(999, 0.05)]
    [InlineData(1001, 0.10)]
    [InlineData(5000, 0.10)]
    public void Discount_rate_follows_the_published_tiers(int units, double expectedRate)
    {
        Assert.Equal((decimal)expectedRate, _calculator.GetDiscountRate(units));
    }

    [Fact]
    public void Unit_price_applies_the_tier_and_rounds_to_four_places()
    {
        Assert.Equal(10.00m, _calculator.GetUnitPrice(10.00m, 0));
        Assert.Equal(9.50m, _calculator.GetUnitPrice(10.00m, 500));
        Assert.Equal(9.00m, _calculator.GetUnitPrice(10.00m, 5000));
        Assert.Equal(3.3333m, _calculator.GetUnitPrice(3.3333m, 99));
    }

    [Fact]
    public void Negative_units_are_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.GetDiscountRate(-1));
    }

    [Fact]
    public void Negative_list_price_is_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.GetUnitPrice(-0.01m, 500));
    }
}
