using ContextTaxLab.Domain;
using ContextTaxLab.Infrastructure;

namespace ContextTaxLab.Tests.Infrastructure;

public sealed class OrderRepositoryTests
{
    [Fact]
    public async Task An_order_is_saved_with_its_lines_and_read_back()
    {
        using var database = new SqliteTestDatabase();
        var product = new Product { Id = Guid.NewGuid(), Sku = "SKU-1", Name = "Product", UnitPrice = 4.20m };
        database.Context.Products.Add(product);
        await database.Context.SaveChangesAsync();

        var order = Order.Create(
            "ref-1",
            new[] { new OrderLine { Id = Guid.NewGuid(), ProductId = product.Id, Quantity = 2 } },
            DateTimeOffset.UnixEpoch);

        var writer = new OrderRepository(database.CreateContext());
        await writer.AddAsync(order);

        var reader = new OrderRepository(database.CreateContext());
        var loaded = await reader.FindAsync(order.Id);

        Assert.NotNull(loaded);
        Assert.Equal("ref-1", loaded!.CustomerReference);
        Assert.Equal(OrderStatus.Draft, loaded.Status);
        Assert.Single(loaded.Lines);
        Assert.Equal(2, loaded.Lines[0].Quantity);
    }

    [Fact]
    public async Task An_unknown_order_is_not_found()
    {
        using var database = new SqliteTestDatabase();
        var repository = new OrderRepository(database.CreateContext());

        Assert.Null(await repository.FindAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task A_status_change_is_persisted()
    {
        using var database = new SqliteTestDatabase();
        var order = Order.Create(null, Array.Empty<OrderLine>(), DateTimeOffset.UnixEpoch);

        var writer = new OrderRepository(database.CreateContext());
        await writer.AddAsync(order);
        order.ChangeStatus(OrderStatus.Submitted);
        await writer.SaveChangesAsync();

        var reader = new OrderRepository(database.CreateContext());
        var loaded = await reader.FindAsync(order.Id);

        Assert.Equal(OrderStatus.Submitted, loaded!.Status);
    }
}
