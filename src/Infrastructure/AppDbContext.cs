using ContextTaxLab.Domain;
using Microsoft.EntityFrameworkCore;

namespace ContextTaxLab.Infrastructure;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderLine> OrderLines => Set<OrderLine>();

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders");
            entity.HasKey(order => order.Id);
            entity.Property(order => order.CustomerReference).HasMaxLength(64);
            entity.Property(order => order.Status).HasConversion<string>().HasMaxLength(16);
            entity.Property(order => order.CreatedAt).IsRequired();
            entity.HasMany(order => order.Lines).WithOne().HasForeignKey(line => line.OrderId);
        });

        modelBuilder.Entity<OrderLine>(entity =>
        {
            entity.ToTable("OrderLines");
            entity.HasKey(line => line.Id);
            entity.Property(line => line.Quantity).IsRequired();
            entity.HasIndex(line => line.OrderId);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(product => product.Id);
            entity.Property(product => product.Sku).HasMaxLength(32).IsRequired();
            entity.Property(product => product.Name).HasMaxLength(128).IsRequired();
            entity.Property(product => product.UnitPrice).IsRequired();
        });
    }
}
