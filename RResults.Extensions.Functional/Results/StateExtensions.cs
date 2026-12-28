using RResults.Results;

namespace RResults.Extensions.Functional.Results;

/// <summary>State-passing overloads: pass data through <paramref name="state"/> to avoid closure allocations.</summary>
public static class StateExtensions
{
    /// <summary>Maps the value. Rust: <c>Result::map</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static Result<TNew, TError> Map<T, TError, TState, TNew>(
        this Result<T, TError> result,
        TState state,
        Func<T, TState, TNew> map)
        where T : notnull
        where TError : notnull
        where TNew : notnull
        where TState : allows ref struct
    {
        if (result.IsOk) return Result<TNew, TError>.Ok(map(result._value!, state));
        if (result.IsError) return Result<TNew, TError>.Error(result._error!);
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Maps the error. Rust: <c>Result::map_err</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static Result<T, TNewError> MapError<T, TError, TState, TNewError>(
        this Result<T, TError> result,
        TState state,
        Func<TError, TState, TNewError> map)
        where T : notnull
        where TError : notnull
        where TNewError : notnull
        where TState : allows ref struct
    {
        if (result.IsOk) return Result<T, TNewError>.Ok(result._value!);
        if (result.IsError) return Result<T, TNewError>.Error(map(result._error!, state));
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Chains an operation that can fail. Rust: <c>Result::and_then</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static Result<TNew, TError> AndThen<T, TError, TState, TNew>(
        this Result<T, TError> result,
        TState state,
        Func<T, TState, Result<TNew, TError>> next)
        where T : notnull
        where TError : notnull
        where TNew : notnull
        where TState : allows ref struct
    {
        if (result.IsOk) return next(result._value!, state);
        if (result.IsError) return Result<TNew, TError>.Error(result._error!);
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Recovers from an error. Rust: <c>Result::or_else</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static Result<T, TNewError> OrElse<T, TError, TState, TNewError>(
        this Result<T, TError> result,
        TState state,
        Func<TError, TState, Result<T, TNewError>> recover)
        where T : notnull
        where TError : notnull
        where TNewError : notnull
        where TState : allows ref struct
    {
        if (result.IsOk) return Result<T, TNewError>.Ok(result._value!);
        if (result.IsError) return recover(result._error!, state);
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Maps the value, or computes a default from the error. Rust: <c>Result::map_or_else</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static TNew MapOrElse<T, TError, TState, TNew>(
        this Result<T, TError> result,
        TState state,
        Func<TError, TState, TNew> defaultValue,
        Func<T, TState, TNew> map)
        where T : notnull
        where TError : notnull
        where TState : allows ref struct
    {
        if (result.IsOk) return map(result._value!, state);
        if (result.IsError) return defaultValue(result._error!, state);
        throw ResultGuard.NotInitialized();
    }

    /// <summary>The value, or one computed from the error. Rust: <c>Result::unwrap_or_else</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static T UnwrapOrElse<T, TError, TState>(
        this Result<T, TError> result,
        TState state,
        Func<TError, TState, T> defaultValue)
        where T : notnull
        where TError : notnull
        where TState : allows ref struct
    {
        if (result.IsOk) return result._value!;
        if (result.IsError) return defaultValue(result._error!, state);
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Success and the value matches. Rust: <c>Result::is_ok_and</c>.</summary>
    public static bool IsOkAnd<T, TError, TState>(
        this Result<T, TError> result,
        TState state,
        Func<T, TState, bool> predicate)
        where T : notnull
        where TError : notnull
        where TState : allows ref struct
        => result.IsOk && predicate(result._value!, state);

    /// <summary>Error and it matches. Rust: <c>Result::is_err_and</c>.</summary>
    public static bool IsErrorAnd<T, TError, TState>(
        this Result<T, TError> result,
        TState state,
        Func<TError, TState, bool> predicate)
        where T : notnull
        where TError : notnull
        where TState : allows ref struct
        => result.IsError && predicate(result._error!, state);

    /// <summary>Runs <paramref name="action"/> on the value. Rust: <c>Result::inspect</c>.</summary>
    public static Result<T, TError> Inspect<T, TError, TState>(
        this Result<T, TError> result,
        TState state,
        Action<T, TState> action)
        where T : notnull
        where TError : notnull
        where TState : allows ref struct
    {
        if (result.IsOk) action(result._value!, state);
        return result;
    }

    /// <summary>Runs <paramref name="action"/> on the error. Rust: <c>Result::inspect_err</c>.</summary>
    public static Result<T, TError> InspectError<T, TError, TState>(
        this Result<T, TError> result,
        TState state,
        Action<TError, TState> action)
        where T : notnull
        where TError : notnull
        where TState : allows ref struct
    {
        if (result.IsError) action(result._error!, state);
        return result;
    }

    /// <summary>Maps both cases. Rust: <c>Result::map_or_else</c> with two closures.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static TResult Match<T, TError, TState, TResult>(
        this Result<T, TError> result,
        TState state,
        Func<T, TState, TResult> ok,
        Func<TError, TState, TResult> error)
        where T : notnull
        where TError : notnull
        where TState : allows ref struct
    {
        if (result.IsOk) return ok(result._value!, state);
        if (result.IsError) return error(result._error!, state);
        throw ResultGuard.NotInitialized();
    }
}
