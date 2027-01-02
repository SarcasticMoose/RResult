namespace RResults.Results.Errors;

/// <summary>Base class for errors with a message, named arguments and nested errors.</summary>
public abstract class BaseError : IError
{
    // Shared by every error without arguments, so it must be truly read-only.
    private static readonly IReadOnlyDictionary<string, object> EmptyArguments = System.Collections.ObjectModel.ReadOnlyDictionary<string, object>.Empty;

    private readonly IReadOnlyDictionary<string, object> _arguments;
    private readonly IError[] _errors;

    /// <inheritdoc/>
    public string Message { get; }
    /// <inheritdoc/>
    public IReadOnlyDictionary<string, object> Arguments => _arguments;
    /// <inheritdoc/>
    public IReadOnlyCollection<IError> Errors => _errors;

    /// <summary>Creates an error with an empty message.</summary>
    public BaseError()
        : this(string.Empty, null, null)
    {
    }

    /// <summary>Creates an error with <paramref name="message"/>.</summary>
    public BaseError(string message)
        : this(message, null, null)
    {
    }

    /// <summary>Creates an error with <paramref name="message"/> and named <paramref name="arguments"/>.</summary>
    public BaseError(string message, IReadOnlyDictionary<string, object> arguments)
        : this(message, arguments, null)
    {
    }

    /// <summary>Creates an error. <paramref name="arguments"/> and <paramref name="nestedErrors"/> are copied.</summary>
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

    /// <summary>The error as indented JSON, including nested errors.</summary>
    public override string ToString()
    {
        return this.ToReadableString();
    }
}
