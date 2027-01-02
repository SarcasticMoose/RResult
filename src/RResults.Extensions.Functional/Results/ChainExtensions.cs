using RResults.Results;

namespace RResults.Extensions.Functional.Results;

/// <summary>Combinators that chain or recover results. Rust: <c>and_then</c>, <c>and</c>, <c>or</c>, <c>or_else</c>, <c>flatten</c>.</summary>
public static class ChainExtensions
{
    /// <summary>Chains an operation that can fail. Rust: <c>Result::and_then</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static Result<TNew, TError> AndThen<T, TError, TNew>(
        this Result<T, TError> result,
        Func<T, Result<TNew, TError>> next)
        where T : notnull
        where TError : notnull
        where TNew : notnull
    {
        if (result.IsOk) return next(result._value!);
        if (result.IsError) return Result<TNew, TError>.Error(result._error!);
        throw ResultGuard.NotInitialized();
    }

    /// <summary><paramref name="other"/> on success. Rust: <c>Result::and</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static Result<TNew, TError> And<T, TError, TNew>(
        this Result<T, TError> result,
        Result<TNew, TError> other)
        where T : notnull
        where TError : notnull
        where TNew : notnull
    {
        if (result.IsOk) return other;
        if (result.IsError) return Result<TNew, TError>.Error(result._error!);
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Recovers from an error. Rust: <c>Result::or_else</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static Result<T, TNewError> OrElse<T, TError, TNewError>(
        this Result<T, TError> result,
        Func<TError, Result<T, TNewError>> recover)
        where T : notnull
        where TError : notnull
        where TNewError : notnull
    {
        if (result.IsOk) return Result<T, TNewError>.Ok(result._value!);
        if (result.IsError) return recover(result._error!);
        throw ResultGuard.NotInitialized();
    }

    /// <summary><paramref name="other"/> on failure. Rust: <c>Result::or</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static Result<T, TNewError> Or<T, TError, TNewError>(
        this Result<T, TError> result,
        Result<T, TNewError> other)
        where T : notnull
        where TError : notnull
        where TNewError : notnull
    {
        if (result.IsOk) return Result<T, TNewError>.Ok(result._value!);
        if (result.IsError) return other;
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Removes one level of nesting. Rust: <c>Result::flatten</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static Result<T, TError> Flatten<T, TError>(this Result<Result<T, TError>, TError> result)
        where T : notnull
        where TError : notnull
        => result.AndThen(inner => inner);
}
