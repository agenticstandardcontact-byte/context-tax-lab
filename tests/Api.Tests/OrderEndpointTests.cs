using System.Net;
using System.Net.Http.Json;
using ContextTaxLab.Contracts;

namespace ContextTaxLab.Tests.Api;

public sealed class OrderEndpointTests
{
    [Fact]
    public async Task A_valid_payload_returns_201_with_the_order()
    {
        using var factory = new LabWebApplicationFactory();
        factory.Initialise();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/orders", new OrderRequest
        {
            CustomerReference = "acme-1",
            Items = new List<LineItemRequest>
            {
                new() { ProductId = factory.WidgetId, Quantity = 2 },
            },
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var body = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(body);
        Assert.NotEqual(Guid.Empty, body!.Id);
        Assert.Equal("acme-1", body.CustomerReference);
        Assert.Equal("Draft", body.Status);
        Assert.Single(body.Items);
        Assert.Equal(2, body.Items[0].Quantity);
    }

    [Fact]
    public async Task A_created_order_can_be_read_back()
    {
        using var factory = new LabWebApplicationFactory();
        factory.Initialise();
        var client = factory.CreateClient();

        var created = await client.PostAsJsonAsync("/api/orders", new OrderRequest
        {
            CustomerReference = "acme-2",
            Items = new List<LineItemRequest> { new() { ProductId = factory.BoltId, Quantity = 1 } },
        });

        var createdBody = await created.Content.ReadFromJsonAsync<OrderResponse>();

        var response = await client.GetAsync($"/api/orders/{createdBody!.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.Equal(createdBody.Id, body!.Id);
        Assert.Equal("ACME-2", body.CustomerReference);
        Assert.Single(body.Items);
    }

    [Fact]
    public async Task An_unknown_order_returns_404()
    {
        using var factory = new LabWebApplicationFactory();
        factory.Initialise();
        var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/orders/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
