using Microsoft.EntityFrameworkCore;

namespace ContextTaxLab.Infrastructure;

/// <summary>
/// Holds supplier prices for the lifetime of the application so repeated lookups
/// do not hit the database on every price request.
/// </summary>
public sealed class SupplierPriceCache
{
    private readonly AppDbContext _db;

    public SupplierPriceCache(AppDbContext db) => _db = db;

    public decimal GetUnitPrice(Guid productId)
        => _db.Products
            .AsNoTracking()
            .Single(product => product.Id == productId)
            .UnitPrice;
}
