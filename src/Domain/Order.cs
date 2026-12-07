namespace ContextTaxLab.Domain;

public enum OrderStatus
{
    Draft = 0,
    Submitted = 1,
    Paid = 2,
    Shipped = 3,
    Cancelled = 4,
}

public sealed class Order
{
    public Guid Id { get; set; }

    public string? CustomerReference { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Draft;

    public DateTimeOffset CreatedAt { get; set; }

    public List<OrderLine> Lines { get; set; } = new();

    public static Order Create(string? customerReference, IEnumerable<OrderLine> lines, DateTimeOffset now)
        => new()
        {
            Id = Guid.NewGuid(),
            CustomerReference = customerReference,
            Status = OrderStatus.Draft,
            CreatedAt = now,
            Lines = lines.ToList(),
        };

    public void ChangeStatus(OrderStatus next)
    {
        if (Status == OrderStatus.Cancelled)
        {
            throw new InvalidOrderStateException(Status, next);
        }

        if (Status == next)
        {
            return;
        }

        Status = next;
    }
}

public sealed class OrderLine
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public Guid ProductId { get; set; }

    public int Quantity { get; set; }
}

public sealed class Product
{
    public Guid Id { get; set; }

    public string Sku { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }
}
