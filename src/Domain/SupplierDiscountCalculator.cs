namespace ContextTaxLab.Domain;

/// <summary>
/// Quantity discount applied to a supplier's list price.
/// Tiers: below 100 units none, 100 to 1000 units five percent, above 1000 units ten percent.
/// </summary>
public sealed class SupplierDiscountCalculator
{
    public decimal GetDiscountRate(int units)
    {
        if (units < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(units), units, "Units cannot be negative.");
        }

        if (units < 100)
        {
            return 0m;
        }

        if (units < 1000)
        {
            return 0.05m;
        }

        return 0.10m;
    }

    public decimal GetUnitPrice(decimal listPrice, int units)
    {
        if (listPrice < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(listPrice), listPrice, "List price cannot be negative.");
        }

        var discounted = listPrice * (1m - GetDiscountRate(units));
        return decimal.Round(discounted, 4, MidpointRounding.AwayFromZero);
    }
}
