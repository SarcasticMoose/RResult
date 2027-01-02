using RResults.Results;

namespace RResults.Extensions.Functional.Results;

/// <summary>Transforms the value or the error of a result.</summary>
public static class MapExtensions
{
    /// <summary>Maps the value. Rust: <c>Result::map</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static Result<TNew, TError> Map<T, TError, TNew>(
        this Result<T, TError> result,
        Func<T, TNew> map)
        where T : notnull
        where TError : notnull
        where TNew : notnull
    {
        if (result.IsOk) return Result<TNew, TError>.Ok(map(result._value!));
        if (result.IsError) return Result<TNew, TError>.Error(result._error!);
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Maps the error. Rust: <c>Result::map_err</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static Result<T, TNewError> MapError<T, TOldError, TNewError>(
        this Result<T, TOldError> result,
        Func<TOldError, TNewError> map)
        where T : notnull
        where TOldError : notnull
        where TNewError : notnull
    {
        if (result.IsOk) return Result<T, TNewError>.Ok(result._value!);
        if (result.IsError) return Result<T, TNewError>.Error(map(result._error!));
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Maps the value, or returns <paramref name="defaultValue"/>. Rust: <c>Result::map_or</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static TNew MapOr<T, TError, TNew>(
        this Result<T, TError> result,
        TNew defaultValue,
        Func<T, TNew> map)
        where T : notnull
        where TError : notnull
    {
        if (result.IsOk) return map(result._value!);
        if (result.IsError) return defaultValue;
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Maps the value, or the error on failure. Rust: <c>Result::map_or_else</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static TNew MapOrElse<T, TError, TNew>(
        this Result<T, TError> result,
        Func<TError, TNew> defaultValue,
        Func<T, TNew> map)
        where T : notnull
        where TError : notnull
    {
        if (result.IsOk) return map(result._value!);
        if (result.IsError) return defaultValue(result._error!);
        throw ResultGuard.NotInitialized();
    }
}
