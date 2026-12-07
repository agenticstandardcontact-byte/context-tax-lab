using ContextTaxLab.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ContextTaxLab.Tests.Api;

/// <summary>
/// Boots the API against a private in-memory SQLite database. The environment is
/// set to Testing so the host does not run migrations.
/// </summary>
public sealed class LabWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private bool _initialised;

    public Guid WidgetId { get; private set; }

    public Guid BoltId { get; private set; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        _connection.Open();

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));
        });
    }

    public void Initialise()
    {
        if (_initialised)
        {
            return;
        }

        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        context.Database.EnsureCreated();

        var widget = new ContextTaxLab.Domain.Product
        {
            Id = Guid.NewGuid(),
            Sku = "WID-1",
            Name = "Widget",
            UnitPrice = 10.50m,
        };
        var bolt = new ContextTaxLab.Domain.Product
        {
            Id = Guid.NewGuid(),
            Sku = "BOL-1",
            Name = "Bolt",
            UnitPrice = 7.25m,
        };

        context.Products.AddRange(widget, bolt);
        context.SaveChanges();

        WidgetId = widget.Id;
        BoltId = bolt.Id;
        _initialised = true;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
