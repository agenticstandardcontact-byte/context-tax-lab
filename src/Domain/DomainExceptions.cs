namespace ContextTaxLab.Domain;

/// <summary>
/// Base type for failures that are part of the domain contract. Each concrete
/// exception carries the HTTP status code the API should answer with.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message)
        : base(message)
    {
    }

    public abstract int StatusCode { get; }
}

public sealed class OrderNotFoundException : DomainException
{
    public OrderNotFoundException(Guid orderId)
        : base($"Order '{orderId}' does not exist.")
    {
        OrderId = orderId;
    }

    public Guid OrderId { get; }

    public override int StatusCode => 404;
}

public sealed class InvalidOrderStateException : DomainException
{
    public InvalidOrderStateException(OrderStatus current, OrderStatus requested)
        : base($"Order in state '{current}' cannot move to '{requested}'.")
    {
        Current = current;
        Requested = requested;
    }

    public OrderStatus Current { get; }

    public OrderStatus Requested { get; }

    public override int StatusCode => 409;
}
