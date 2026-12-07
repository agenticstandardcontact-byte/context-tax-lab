using ContextTaxLab.Domain;
using Microsoft.EntityFrameworkCore;

namespace ContextTaxLab.Infrastructure;

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken cancellationToken = default);

    Task<Order?> FindAsync(Guid orderId, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public sealed class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _db;

    public OrderRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        _db.Orders.Add(order);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<Order?> FindAsync(Guid orderId, CancellationToken cancellationToken = default)
        => _db.Orders
            .Include(order => order.Lines)
            .SingleOrDefaultAsync(order => order.Id == orderId, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}
