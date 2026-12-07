using System.Text.Json;
using ContextTaxLab.Contracts;

namespace ContextTaxLab.Tests.Contracts;

public sealed class OrderEventSerialisationTests
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    [Fact]
    public void Concrete_event_round_trips_with_all_members()
    {
        var shippedAt = new DateTimeOffset(2026, 2, 3, 4, 5, 6, TimeSpan.Zero);
        var original = new OrderShipped
        {
            OrderId = Guid.NewGuid(),
            OccurredAt = shippedAt,
            Carrier = "Northwind Freight",
            TrackingNumber = "TRACK-9001",
            ShippedAt = shippedAt,
        };

        var json = JsonSerializer.Serialize(original, Options);
        var roundTripped = JsonSerializer.Deserialize<OrderShipped>(json, Options);

        Assert.NotNull(roundTripped);
        Assert.Equal(original.OrderId, roundTripped!.OrderId);
        Assert.Equal(original.OccurredAt, roundTripped.OccurredAt);
        Assert.Equal(original.Carrier, roundTripped.Carrier);
        Assert.Equal(original.TrackingNumber, roundTripped.TrackingNumber);
        Assert.Equal(original.ShippedAt, roundTripped.ShippedAt);
    }

    [Fact]
    public void Wire_names_of_existing_members_are_unchanged()
    {
        var created = new OrderCreated
        {
            OrderId = Guid.NewGuid(),
            OccurredAt = DateTimeOffset.UnixEpoch,
            CustomerReference = "acme-1",
            LineItemCount = 3,
        };

        var json = JsonSerializer.Serialize(created, Options);
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        Assert.True(root.TryGetProperty("order_id", out _));
        Assert.True(root.TryGetProperty("occurred_at", out _));
        Assert.True(root.TryGetProperty("schema_version", out _));
        Assert.True(root.TryGetProperty("customer_reference", out _));
        Assert.True(root.TryGetProperty("line_item_count", out _));
        Assert.False(root.TryGetProperty("orderId", out _));
    }

    [Fact]
    public void Every_derived_event_exposes_the_base_members()
    {
        var occurredAt = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);
        var events = new OrderEvent[]
        {
            new OrderCreated { OrderId = Guid.NewGuid(), OccurredAt = occurredAt, LineItemCount = 1 },
            new OrderStatusChanged { OrderId = Guid.NewGuid(), OccurredAt = occurredAt, From = "Draft", To = "Submitted" },
            new OrderShipped { OrderId = Guid.NewGuid(), OccurredAt = occurredAt, Carrier = "Carrier", TrackingNumber = "T-1" },
            new OrderCancelled { OrderId = Guid.NewGuid(), OccurredAt = occurredAt, Reason = "Customer request", CancelledBy = "ops" },
        };

        foreach (var orderEvent in events)
        {
            using var document = JsonDocument.Parse(JsonSerializer.Serialize(orderEvent, Options));
            var root = document.RootElement;

            Assert.True(root.TryGetProperty("order_id", out var orderId));
            Assert.Equal(orderEvent.OrderId, orderId.GetGuid());
            Assert.True(root.TryGetProperty("schema_version", out _));
        }
    }
}
