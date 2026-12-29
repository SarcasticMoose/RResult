using RResults.Results.Errors;

namespace RResults.Extensions.AspNetCore.Tests;

public sealed class ValidationError(
    string message,
    IReadOnlyDictionary<string, object>? arguments = null,
    IEnumerable<IError>? nested = null)
    : BaseError(message, arguments, nested);

public sealed class NotFoundError(string message) : BaseError(message), IHttpError
{
    public int StatusCode => 404;
}

public sealed record User(int Id, string Name);

public sealed class FieldError(string message, string pointer, IEnumerable<IError>? nested = null)
    : BaseError(message, null, nested), IPointerError
{
    public string Pointer { get; } = pointer;
}
