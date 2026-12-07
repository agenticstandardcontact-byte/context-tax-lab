using System.Text.Json.Serialization;

namespace ContextTaxLab.Contracts;

/// <summary>
/// Message published when something happens to an order. Consumers receive the
/// base type and dispatch on the concrete type.
/// </summary>
public abstract class OrderEvent
{
    [JsonPropertyName("order_id")]
    public Guid OrderId { get; init; }

    [JsonPropertyName("occurred_at")]
    public DateTimeOffset OccurredAt { get; init; }

    [JsonPropertyName("schema_version")]
    public int SchemaVersion { get; init; } = 1;
}

public sealed class OrderCreated : OrderEvent
{
    [JsonPropertyName("customer_reference")]
    public string? CustomerReference { get; init; }

    [JsonPropertyName("line_item_count")]
    public int LineItemCount { get; init; }
}

public sealed class OrderStatusChanged : OrderEvent
{
    [JsonPropertyName("from_status")]
    public string From { get; init; } = string.Empty;

    [JsonPropertyName("to_status")]
    public string To { get; init; } = string.Empty;
}

public sealed class OrderShipped : OrderEvent
{
    [JsonPropertyName("carrier")]
    public string Carrier { get; init; } = string.Empty;

    [JsonPropertyName("tracking_number")]
    public string TrackingNumber { get; init; } = string.Empty;

    [JsonPropertyName("shipped_at")]
    public DateTimeOffset ShippedAt { get; init; }
}

public sealed class OrderCancelled : OrderEvent
{
    [JsonPropertyName("reason")]
    public string Reason { get; init; } = string.Empty;

    [JsonPropertyName("cancelled_by")]
    public string CancelledBy { get; init; } = string.Empty;
}
