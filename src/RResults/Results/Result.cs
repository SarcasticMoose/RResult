using System.ComponentModel;
using System.Runtime.CompilerServices;
using RResults.Options;
using RResults.Results.Errors;

namespace RResults.Results;

/// <summary>Either <see cref="Ok{T}"/> or <see cref="Err{TError}"/>.</summary>
[Union]
public readonly struct Result<T, TError> : IResult<Result<T, TError>, T, TError>, IUnion
    where TError : notnull
    where T : notnull
{
    private const byte UninitializedTag = 0;
    private const byte OkTag = 1;
    private const byte ErrorTag = 2;

    internal readonly T? _value;
    internal readonly TError? _error;
    private readonly byte _tag;

    /// <summary>Creates a result representing success.</summary>
    public Result(Ok<T> ok)
    {
        _value = ok.Value;
        _tag = OkTag;
    }

    /// <summary>Creates a result representing failure.</summary>
    public Result(Err<TError> err)
    {
        _error = err.Error;
        _tag = ErrorTag;
    }

    /// <summary>Creates a result representing success.</summary>
    public static Result<T, TError> Ok(T value) => new(new Ok<T>(value));

    /// <summary>Creates a result representing failure.</summary>
    public static Result<T, TError> Error(TError error) => new(new Err<TError>(error));

    /// <summary>Wraps an <c>Ok</c> case.</summary>
    public static implicit operator Result<T, TError>(Ok<T> ok) => new(ok);

    /// <summary>Wraps an <c>Err</c> case.</summary>
    public static implicit operator Result<T, TError>(Err<TError> err) => new(err);

    /// <summary>Whether the result is a success.</summary>
    public bool IsOk => _tag == OkTag;

    /// <summary>Whether the result is a failure.</summary>
    public bool IsError => _tag == ErrorTag;

    /// <summary><c>false</c> for <c>default</c>.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool HasValue => _tag != UninitializedTag;

    /// <summary>The current case, boxed; <c>null</c> for <c>default</c>.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public object? Value => _tag switch
    {
        OkTag => new Ok<T>(_value!),
        ErrorTag => new Err<TError>(_error!),
        _ => null
    };

    /// <summary>The value as <c>Some</c>, otherwise <c>None</c>. Rust: <c>Result::ok</c>.</summary>
    public Option<T> Ok() => _tag == OkTag ? Option<T>.Some(_value!) : Option<T>.None;

    /// <summary>The error as <c>Some</c>, otherwise <c>None</c>. Rust: <c>Result::err</c>.</summary>
    public Option<TError> Error() => _tag == ErrorTag ? Option<TError>.Some(_error!) : Option<TError>.None;

    /// <summary>Gets the <c>Ok</c> case.</summary>
    /// <returns><c>true</c> when the result is a success.</returns>
    public bool TryGetValue(out Ok<T> value)
    {
        value = new Ok<T>(_value!);
        return _tag == OkTag;
    }

    /// <summary>Gets the <c>Err</c> case.</summary>
    /// <returns><c>true</c> when the result is a failure.</returns>
    public bool TryGetValue(out Err<TError> value)
    {
        value = new Err<TError>(_error!);
        return _tag == ErrorTag;
    }

    /// <summary>Returns the value, or throws on an error. Rust: <c>Result::unwrap</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is an error or <c>default</c>.</exception>
    public T UnwrapOrThrow() => _tag switch
    {
        OkTag => _value!,
        ErrorTag => throw new InvalidOperationException(
            $"Called UnwrapOrThrow on an error: {(_error is IError e ? e.Message : _error!.ToString())}"),
        _ => throw new InvalidOperationException("Result is not initialized")
    };

    /// <summary>Returns <paramref name="ok"/> applied to the value, or <paramref name="error"/> applied to the error.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public TResult Match<TResult>(
        Func<T, TResult> ok,
        Func<TError, TResult> error)
    {
        return _tag switch
        {
            OkTag => ok(_value!),
            ErrorTag => error(_error!),
            _ => throw new InvalidOperationException("Result is not initialized")
        };
    }
}
