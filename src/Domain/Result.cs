namespace ContextTaxLab.Domain;

public enum ResultStatus
{
    Ok = 0,
    Created = 1,
    Invalid = 2,
    NotFound = 3,
    Conflict = 4,
}

/// <summary>
/// Outcome of a handler. Endpoints translate a result into an HTTP response;
/// handlers never touch <c>HttpContext</c>.
/// </summary>
public sealed class Result<T>
{
    private Result(ResultStatus status, T? value, IReadOnlyDictionary<string, string[]>? errors, string? detail)
    {
        Status = status;
        Value = value;
        Errors = errors;
        Detail = detail;
    }

    public ResultStatus Status { get; }

    public T? Value { get; }

    public IReadOnlyDictionary<string, string[]>? Errors { get; }

    public string? Detail { get; }

    public static Result<T> Ok(T value) => new(ResultStatus.Ok, value, null, null);

    public static Result<T> Created(T value) => new(ResultStatus.Created, value, null, null);

    public static Result<T> Invalid(string field, string message)
        => new(ResultStatus.Invalid, default, new Dictionary<string, string[]> { [field] = new[] { message } }, null);

    public static Result<T> NotFound(string detail) => new(ResultStatus.NotFound, default, null, detail);

    public static Result<T> Conflict(string detail) => new(ResultStatus.Conflict, default, null, detail);
}
