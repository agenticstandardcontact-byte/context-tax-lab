using System.Net;
using System.Net.Http.Json;
using ContextTaxLab.Contracts;
using ContextTaxLab.Api.Authentication;

namespace ContextTaxLab.Tests.Api;

public sealed class OrderStatusEndpointTests
{
    [Fact]
    public async Task An_anonymous_caller_is_rejected()
    {
        using var factory = new LabWebApplicationFactory();
        factory.Initialise();
        var client = factory.CreateClient();
        var orderId = await CreateOrderAsync(client, factory);

        var response = await client.PutAsJsonAsync(
            $"/api/orders/{orderId}/status",
            new OrderStatusChangeRequest { Status = "Submitted" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task A_caller_with_the_write_role_can_change_the_status()
    {
        using var factory = new LabWebApplicationFactory();
        factory.Initialise();
        var client = factory.CreateClient();
        var orderId = await CreateOrderAsync(client, factory);

        var response = await client.SendAsync(StatusRequest(orderId, "Submitted", "user-1", "orders.write"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.Equal("Submitted", body!.Status);
    }

    [Fact]
    public async Task An_unknown_order_returns_404_for_an_authenticated_caller()
    {
        using var factory = new LabWebApplicationFactory();
        factory.Initialise();
        var client = factory.CreateClient();

        var response = await client.SendAsync(StatusRequest(Guid.NewGuid(), "Submitted", "user-1", "orders.write"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task An_unknown_status_value_returns_400_with_the_field_named()
    {
        using var factory = new LabWebApplicationFactory();
        factory.Initialise();
        var client = factory.CreateClient();
        var orderId = await CreateOrderAsync(client, factory);

        var response = await client.SendAsync(StatusRequest(orderId, "Teleported", "user-1", "orders.write"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("status", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task A_cancelled_order_cannot_change_status_and_maps_to_409()
    {
        using var factory = new LabWebApplicationFactory();
        factory.Initialise();
        var client = factory.CreateClient();
        var orderId = await CreateOrderAsync(client, factory);

        var cancelled = await client.SendAsync(StatusRequest(orderId, "Cancelled", "user-1", "orders.write"));
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);

        var response = await client.SendAsync(StatusRequest(orderId, "Shipped", "user-1", "orders.write"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    private static async Task<Guid> CreateOrderAsync(HttpClient client, LabWebApplicationFactory factory)
    {
        var created = await client.PostAsJsonAsync("/api/orders", new OrderRequest
        {
            CustomerReference = "acme-1",
            Items = new List<LineItemRequest> { new() { ProductId = factory.WidgetId, Quantity = 1 } },
        });

        created.EnsureSuccessStatusCode();
        var body = await created.Content.ReadFromJsonAsync<OrderResponse>();
        return body!.Id;
    }

    private static HttpRequestMessage StatusRequest(Guid orderId, string status, string userId, string? roles)
    {
        var request = new HttpRequestMessage(HttpMethod.Put, $"/api/orders/{orderId}/status")
        {
            Content = JsonContent.Create(new OrderStatusChangeRequest { Status = status }),
        };
        request.Headers.Add(FixtureAuthenticationHandler.UserHeader, userId);
        if (roles is not null)
        {
            request.Headers.Add(FixtureAuthenticationHandler.RolesHeader, roles);
        }

        return request;
    }
}
