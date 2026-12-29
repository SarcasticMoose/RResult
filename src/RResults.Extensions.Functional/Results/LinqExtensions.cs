using RResults.Results;

namespace RResults.Extensions.Functional.Results;

/// <summary>LINQ query syntax for <see cref="Result{T, TError}"/>; the first error short-circuits.</summary>
public static class LinqExtensions
{
    /// <summary>Maps the value. Rust: <c>Result::map</c>. Used by <c>select</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static Result<TNew, TError> Select<T, TError, TNew>(
        this Result<T, TError> result,
        Func<T, TNew> selector)
        where T : notnull
        where TError : notnull
        where TNew : notnull
    {
        if (result.IsOk) return Result<TNew, TError>.Ok(selector(result._value!));
        if (result.IsError) return Result<TNew, TError>.Error(result._error!);
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Chains a second result and projects both values. Used by <c>from ... from ... select</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when either result is <c>default</c>.</exception>
    public static Result<TNew, TError> SelectMany<T, TError, TNext, TNew>(
        this Result<T, TError> result,
        Func<T, Result<TNext, TError>> next,
        Func<T, TNext, TNew> projector)
        where T : notnull
        where TError : notnull
        where TNext : notnull
        where TNew : notnull
    {
        if (result.IsError) return Result<TNew, TError>.Error(result._error!);
        if (!result.IsOk) throw ResultGuard.NotInitialized();

        var value = result._value!;
        var inner = next(value);
        if (inner.IsOk) return Result<TNew, TError>.Ok(projector(value, inner._value!));
        if (inner.IsError) return Result<TNew, TError>.Error(inner._error!);
        throw ResultGuard.NotInitialized();
    }
}
