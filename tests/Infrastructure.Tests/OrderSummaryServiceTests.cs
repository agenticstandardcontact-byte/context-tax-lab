using ContextTaxLab.Domain;
using ContextTaxLab.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ContextTaxLab.Tests.Infrastructure;

public sealed class OrderSummaryServiceTests
{
    [Fact]
    public async Task Summary_totals_match_the_seeded_fixtures()
    {
        using var database = new SqliteTestDatabase();
        var (first, second, third) = await SeedAsync(database.Context);

        var service = new OrderSummaryService(database.CreateContext());
        var summaries = await service.SummariseAsync(new[] { first, second });

        Assert.Equal(2, summaries.Count);

        var firstSummary = Assert.Single(summaries, summary => summary.OrderId == first);
        Assert.Equal("acme-1", firstSummary.CustomerReference);
        Assert.Equal(OrderStatus.Draft, firstSummary.Status);
        Assert.Equal(2, firstSummary.LineItemCount);
        Assert.Equal(42.75m, firstSummary.Total);

        var secondSummary = Assert.Single(summaries, summary => summary.OrderId == second);
        Assert.Equal(3, secondSummary.LineItemCount);
        Assert.Equal(32.50m, secondSummary.Total);

        Assert.DoesNotContain(summaries, summary => summary.OrderId == third);
    }

    [Fact]
    public async Task Unknown_orders_are_skipped()
    {
        using var database = new SqliteTestDatabase();
        await SeedAsync(database.Context);

        var service = new OrderSummaryService(database.CreateContext());
        var summaries = await service.SummariseAsync(new[] { Guid.NewGuid() });

        Assert.Empty(summaries);
    }

    [Fact]
    public async Task Empty_selection_returns_no_summaries()
    {
        using var database = new SqliteTestDatabase();

        var service = new OrderSummaryService(database.CreateContext());
        var summaries = await service.SummariseAsync(Array.Empty<Guid>());

        Assert.Empty(summaries);
    }

    private static async Task<(Guid First, Guid Second, Guid Third)> SeedAsync(AppDbContext context)
    {
        var widgets = new Product { Id = Guid.NewGuid(), Sku = "WID-1", Name = "Widget", UnitPrice = 10.50m };
        var bolts = new Product { Id = Guid.NewGuid(), Sku = "BOL-1", Name = "Bolt", UnitPrice = 7.25m };
        var gaskets = new Product { Id = Guid.NewGuid(), Sku = "GAS-1", Name = "Gasket", UnitPrice = 3.00m };

        context.Products.AddRange(widgets, bolts, gaskets);

        var first = Order.Create(
            "acme-1",
            new[]
            {
                new OrderLine { Id = Guid.NewGuid(), ProductId = widgets.Id, Quantity = 2 },
                new OrderLine { Id = Guid.NewGuid(), ProductId = bolts.Id, Quantity = 3 },
            },
            new DateTimeOffset(2026, 1, 5, 9, 0, 0, TimeSpan.Zero));

        var second = Order.Create(
            "acme-2",
            new[]
            {
                new OrderLine { Id = Guid.NewGuid(), ProductId = gaskets.Id, Quantity = 4 },
                new OrderLine { Id = Guid.NewGuid(), ProductId = gaskets.Id, Quantity = 2 },
                new OrderLine { Id = Guid.NewGuid(), ProductId = bolts.Id, Quantity = 2 },
            },
            new DateTimeOffset(2026, 1, 6, 9, 0, 0, TimeSpan.Zero));

        var third = Order.Create(
            null,
            new[] { new OrderLine { Id = Guid.NewGuid(), ProductId = widgets.Id, Quantity = 1 } },
            new DateTimeOffset(2026, 1, 7, 9, 0, 0, TimeSpan.Zero));

        context.Orders.AddRange(first, second, third);
        await context.SaveChangesAsync();

        return (first.Id, second.Id, third.Id);
    }
}
