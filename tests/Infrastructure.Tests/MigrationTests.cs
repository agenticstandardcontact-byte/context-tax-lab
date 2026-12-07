using ContextTaxLab.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ContextTaxLab.Tests.Infrastructure;

public sealed class MigrationTests
{
    [Fact]
    public async Task Migrations_apply_cleanly_to_a_fresh_database()
    {
        using var database = new SqliteTestDatabase();

        var pending = await database.Context.Database.GetPendingMigrationsAsync();
        var applied = await database.Context.Database.GetAppliedMigrationsAsync();

        Assert.Empty(pending);
        Assert.NotEmpty(applied);
    }

    [Fact]
    public async Task Fresh_database_exposes_the_expected_tables()
    {
        using var database = new SqliteTestDatabase();

        Assert.Empty(await database.Context.Products.ToListAsync());
        Assert.Empty(await database.Context.Orders.ToListAsync());
        Assert.Empty(await database.Context.OrderLines.ToListAsync());
    }

    [Fact]
    public async Task Model_and_database_agree_on_the_mapped_tables()
    {
        using var database = new SqliteTestDatabase();

        var tables = new List<string>();
        var connection = database.Context.Database.GetDbConnection();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT name FROM sqlite_master WHERE type = 'table' ORDER BY name";
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            tables.Add(reader.GetString(0));
        }

        Assert.Contains("Orders", tables);
        Assert.Contains("OrderLines", tables);
        Assert.Contains("Products", tables);
    }
}
