using RResults.Options;

namespace RResults.Results;

/// <summary>Non-generic view of a result. Casting a struct to it boxes.</summary>
public interface IResult
{
    /// <summary>Whether the result is a success.</summary>
    bool IsOk { get; }

    /// <summary>Indicates whether the result is a failure.</summary>
    bool IsError { get; }
}

/// <summary>Typed view of a result, for generic code that knows the value and error types.</summary>
public interface IResult<T, TError> : IResult
    where TError : notnull
{
    /// <summary>The value as <c>Some</c>, otherwise <c>None</c>.</summary>
    public Option<T> Ok();
    /// <summary>The error as <c>Some</c>, otherwise <c>None</c>.</summary>
    public Option<TError> Error();
}

/// <summary>Creates a failed <typeparamref name="TSelf"/> without knowing its value type.</summary>
public interface IErrorFactory<TSelf, in TError>
    where TSelf : IErrorFactory<TSelf, TError>
    where TError : notnull
{
    /// <summary>Creates a result representing failure.</summary>
    static abstract TSelf Error(TError error);
}

/// <summary>Typed result that generic code can also create, through static abstract factories.</summary>
public interface IResult<TSelf, T, TError> : IResult<T, TError>, IErrorFactory<TSelf, TError>
    where TSelf : IResult<TSelf, T, TError>
    where TError : notnull
{
    /// <summary>Creates a result representing success.</summary>
    static abstract TSelf Ok(T value);
}