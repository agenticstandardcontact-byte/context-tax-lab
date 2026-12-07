using ContextTaxLab.Domain;
using Microsoft.EntityFrameworkCore;

namespace ContextTaxLab.Infrastructure;

public sealed record OrderSummary(
    Guid OrderId,
    string? CustomerReference,
    OrderStatus Status,
    decimal Total,
    int LineItemCount);

public sealed class OrderSummaryService
{
    private readonly AppDbContext _db;

    public OrderSummaryService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<OrderSummary>> SummariseAsync(
        IReadOnlyCollection<Guid> orderIds,
        CancellationToken cancellationToken = default)
    {
        var summaries = new List<OrderSummary>(orderIds.Count);

        foreach (var orderId in orderIds)
        {
            var order = await _db.Orders.SingleOrDefaultAsync(o => o.Id == orderId, cancellationToken);
            if (order is null)
            {
                continue;
            }

            var lines = await _db.OrderLines
                .Where(line => line.OrderId == orderId)
                .ToListAsync(cancellationToken);

            var total = 0m;
            foreach (var line in lines)
            {
                var product = await _db.Products.SingleAsync(p => p.Id == line.ProductId, cancellationToken);
                total += product.UnitPrice * line.Quantity;
            }

            summaries.Add(new OrderSummary(order.Id, order.CustomerReference, order.Status, total, lines.Count));
        }

        return summaries;
    }
}
