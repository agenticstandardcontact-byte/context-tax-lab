using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ContextTaxLab.Contracts;

namespace ContextTaxLab.Tests.Api;

public sealed class ExceptionHandlingTests
{
    [Fact]
    public async Task A_domain_exception_returns_problem_details_with_its_status()
    {
        using var factory = new LabWebApplicationFactory();
        factory.Initialise();
        var client = factory.CreateClient();

        var created = await client.PostAsJsonAsync("/api/orders", new OrderRequest
        {
            CustomerReference = "acme-3",
            Items = new List<LineItemRequest> { new() { ProductId = factory.WidgetId, Quantity = 1 } },
        });
        var order = await created.Content.ReadFromJsonAsync<OrderResponse>();

        var request = new HttpRequestMessage(HttpMethod.Put, $"/api/orders/{order!.Id}/status")
        {
            Content = JsonContent.Create(new OrderStatusChangeRequest { Status = "Cancelled" }),
        };
        request.Headers.Add("X-User-Id", "user-1");
        request.Headers.Add("X-User-Roles", "orders.write");
        await client.SendAsync(request);

        var second = new HttpRequestMessage(HttpMethod.Put, $"/api/orders/{order.Id}/status")
        {
            Content = JsonContent.Create(new OrderStatusChangeRequest { Status = "Shipped" }),
        };
        second.Headers.Add("X-User-Id", "user-1");
        second.Headers.Add("X-User-Roles", "orders.write");
        var response = await client.SendAsync(second);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(409, document.RootElement.GetProperty("status").GetInt32());
    }
}
