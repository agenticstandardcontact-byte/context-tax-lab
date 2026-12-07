namespace ContextTaxLab.Contracts;

public sealed class OrderRequest
{
    public string? CustomerReference { get; init; }

    public List<LineItemRequest>? Items { get; init; }
}

public sealed class LineItemRequest
{
    public Guid ProductId { get; init; }

    public int Quantity { get; init; }
}

public sealed record OrderResponse
{
    public Guid Id { get; init; }

    public string? CustomerReference { get; init; }

    public string Status { get; init; } = string.Empty;

    public DateTimeOffset CreatedAt { get; init; }

    public List<OrderLineResponse> Items { get; init; } = new();
}

public sealed class OrderLineResponse
{
    public Guid ProductId { get; init; }

    public int Quantity { get; init; }
}

public sealed class OrderStatusChangeRequest
{
    public string? Status { get; init; }
}
