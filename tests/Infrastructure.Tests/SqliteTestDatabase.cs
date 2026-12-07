using ContextTaxLab.Domain;
using ContextTaxLab.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ContextTaxLab.Tests.Infrastructure;

/// <summary>
/// A migrated SQLite database held open in memory for the duration of a test.
/// </summary>
public sealed class SqliteTestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;

    public SqliteTestDatabase()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        Context = CreateContext();
        Context.Database.Migrate();
    }

    public AppDbContext Context { get; }

    public AppDbContext CreateContext()
        => new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options);

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
