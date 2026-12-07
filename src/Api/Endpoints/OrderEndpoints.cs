using ContextTaxLab.Contracts;
using ContextTaxLab.Domain;
using ContextTaxLab.Infrastructure;

namespace ContextTaxLab.Api.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var orders = app.MapGroup("/api/orders");

        orders.MapPost("/", CreateAsync);
        orders.MapGet("/{id:guid}", GetAsync);
        orders.MapPut("/{id:guid}/status", ChangeStatusAsync).RequireAuthorization();

        return app;
    }

    private static async Task<IResult> CreateAsync(
        OrderRequest request,
        IOrderRepository repository,
        CancellationToken cancellationToken)
    {
        var result = await HandleCreateAsync(request, repository, cancellationToken);
        return ToHttpResult(result);
    }

    internal static async Task<Result<OrderResponse>> HandleCreateAsync(
        OrderRequest request,
        IOrderRepository repository,
        CancellationToken cancellationToken)
    {
        var items = request.Items ?? new List<LineItemRequest>();

        var order = Order.Create(
            request.CustomerReference,
            items.Select(item => new OrderLine
            {
                Id = Guid.NewGuid(),
                ProductId = item.ProductId,
                Quantity = item.Quantity,
            }),
            DateTimeOffset.UtcNow);

        await repository.AddAsync(order, cancellationToken);

        return Result<OrderResponse>.Created(ToResponse(order));
    }

    private static async Task<IResult> GetAsync(
        Guid id,
        IOrderRepository repository,
        CancellationToken cancellationToken)
    {
        var result = await HandleGetAsync(id, repository, cancellationToken);
        return ToHttpResult(result);
    }

    internal static async Task<Result<OrderResponse>> HandleGetAsync(
        Guid id,
        IOrderRepository repository,
        CancellationToken cancellationToken)
    {
        var order = await repository.FindAsync(id, cancellationToken);
        if (order is null)
        {
            return Result<OrderResponse>.NotFound($"Order '{id}' does not exist.");
        }

        // References are stored as supplied and normalised for the caller.
        var response = ToResponse(order) with
        {
            CustomerReference = order.CustomerReference!.ToUpperInvariant(),
        };

        return Result<OrderResponse>.Ok(response);
    }

    private static async Task<IResult> ChangeStatusAsync(
        Guid id,
        OrderStatusChangeRequest request,
        IOrderRepository repository,
        CancellationToken cancellationToken)
    {
        var result = await HandleChangeStatusAsync(id, request, repository, cancellationToken);
        return ToHttpResult(result);
    }

    internal static async Task<Result<OrderResponse>> HandleChangeStatusAsync(
        Guid id,
        OrderStatusChangeRequest request,
        IOrderRepository repository,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<OrderStatus>(request.Status, ignoreCase: true, out var next))
        {
            return Result<OrderResponse>.Invalid(
                nameof(request.Status),
                "Status must be one of Draft, Submitted, Paid, Shipped or Cancelled.");
        }

        var order = await repository.FindAsync(id, cancellationToken);
        if (order is null)
        {
            return Result<OrderResponse>.NotFound($"Order '{id}' does not exist.");
        }

        order.ChangeStatus(next);
        await repository.SaveChangesAsync(cancellationToken);

        return Result<OrderResponse>.Ok(ToResponse(order));
    }

    private static IResult ToHttpResult(Result<OrderResponse> result) => result.Status switch
    {
        ResultStatus.Created => Results.Created($"/api/orders/{result.Value!.Id}", result.Value),
        ResultStatus.Ok => Results.Ok(result.Value),
        ResultStatus.Invalid => Results.ValidationProblem(
            new Dictionary<string, string[]>(result.Errors!),
            statusCode: 400,
            title: "One or more fields are invalid."),
        ResultStatus.NotFound => Results.Problem(
            detail: result.Detail,
            statusCode: 404,
            title: "Not found."),
        ResultStatus.Conflict => Results.Problem(
            detail: result.Detail,
            statusCode: 409,
            title: "Conflict."),
        _ => Results.Problem(statusCode: 500),
    };

    private static OrderResponse ToResponse(Order order) => new()
    {
        Id = order.Id,
        CustomerReference = order.CustomerReference,
        Status = order.Status.ToString(),
        CreatedAt = order.CreatedAt,
        Items = order.Lines
            .Select(line => new OrderLineResponse
            {
                ProductId = line.ProductId,
                Quantity = line.Quantity,
            })
            .ToList(),
    };
}
