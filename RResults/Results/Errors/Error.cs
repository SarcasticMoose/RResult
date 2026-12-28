using RResults.Results.Errors.Extensions;

namespace RResults.Results.Errors;

public abstract class BaseError : IError
{
    // Shared by every error without arguments, so it must be truly read-only.
    private static readonly IReadOnlyDictionary<string, object> EmptyArguments = System.Collections.ObjectModel.ReadOnlyDictionary<string, object>.Empty;

    private readonly IReadOnlyDictionary<string, object> _arguments;
    private readonly IError[] _errors;

    public string Message { get; }
    public IReadOnlyDictionary<string, object> Arguments => _arguments;
    public IReadOnlyCollection<IError> Errors => _errors;

    public BaseError()
        : this(string.Empty, null, null)
    {
    }

    public BaseError(string message)
        : this(message, null, null)
    {
    }

    public BaseError(string message, IReadOnlyDictionary<string, object> arguments)
        : this(message, arguments, null)
    {
    }

    public BaseError(string message,
        IReadOnlyDictionary<string, object>? arguments = null,
        IEnumerable<IError>? nestedErrors = null)
    {
        Message = message;

        _arguments = arguments is { Count: > 0 }
            ? new Dictionary<string, object>(arguments)
            : EmptyArguments;

        _errors = nestedErrors is null ? Array.Empty<IError>() : CopyErrors(nestedErrors);
    }

    private static IError[] CopyErrors(IEnumerable<IError> nestedErrors)
    {
        var copy = nestedErrors.ToArray();
        return copy.Length == 0 ? Array.Empty<IError>() : copy;
    }

    public override string ToString()
    {
        return this.ToReadableString();
    }
}
