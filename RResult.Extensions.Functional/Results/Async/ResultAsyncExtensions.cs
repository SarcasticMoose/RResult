using System.Runtime.CompilerServices;
using RResult.Results;

namespace RResult.Extensions.Functional.Results;

/// <summary>Result operations with async callbacks.</summary>
/// <remarks>
/// The methods are not <c>async</c>: a synchronous branch or an already completed callback returns a
/// <see cref="ValueTask{TResult}"/> without allocating. A <c>Task</c> returned by a callback is wrapped in a
/// <c>ValueTask</c> (no allocation), so both callback kinds share one implementation.
/// The <c>ValueTask</c> overloads have priority, so <c>async</c> lambdas bind to them.
/// </remarks>
public static class ResultAsyncExtensions
{
    // ---------- Map / MapError ----------

    /// <summary>Async <c>Map</c>: maps the success value, leaving an error untouched.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(this Result<T, TError> result, Func<T, ValueTask<TNew>> map)
        where T : notnull where TError : notnull where TNew : notnull
    {
        if (result.IsOk) return AsOk<TNew, TError>(map(result._value!));
        if (result.IsError) return new(Result<TNew, TError>.Error(result._error!));
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Async <c>Map</c> with a <see cref="Task{TResult}"/> callback.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(this Result<T, TError> result, Func<T, Task<TNew>> map)
        where T : notnull where TError : notnull where TNew : notnull
    {
        if (result.IsOk) return AsOk<TNew, TError>(new ValueTask<TNew>(map(result._value!)));
        if (result.IsError) return new(Result<TNew, TError>.Error(result._error!));
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Async <c>MapError</c>: maps the error, leaving a success value untouched.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(this Result<T, TError> result, Func<TError, ValueTask<TNewError>> map)
        where T : notnull where TError : notnull where TNewError : notnull
    {
        if (result.IsOk) return new(Result<T, TNewError>.Ok(result._value!));
        if (result.IsError) return AsError<T, TNewError>(map(result._error!));
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Async <c>MapError</c> with a <see cref="Task{TResult}"/> callback.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(this Result<T, TError> result, Func<TError, Task<TNewError>> map)
        where T : notnull where TError : notnull where TNewError : notnull
    {
        if (result.IsOk) return new(Result<T, TNewError>.Ok(result._value!));
        if (result.IsError) return AsError<T, TNewError>(new ValueTask<TNewError>(map(result._error!)));
        throw ResultGuard.NotInitialized();
    }

    // ---------- AndThen / OrElse ----------

    /// <summary>Async <c>AndThen</c>: chains an async operation that can fail.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(this Result<T, TError> result, Func<T, ValueTask<Result<TNew, TError>>> next)
        where T : notnull where TError : notnull where TNew : notnull
    {
        if (result.IsOk) return next(result._value!);
        if (result.IsError) return new(Result<TNew, TError>.Error(result._error!));
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Async <c>AndThen</c> with a <see cref="Task{TResult}"/> callback.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(this Result<T, TError> result, Func<T, Task<Result<TNew, TError>>> next)
        where T : notnull where TError : notnull where TNew : notnull
    {
        if (result.IsOk) return new(next(result._value!));
        if (result.IsError) return new(Result<TNew, TError>.Error(result._error!));
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Async <c>OrElse</c>: recovers from an error with an async operation.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(this Result<T, TError> result, Func<TError, ValueTask<Result<T, TNewError>>> recover)
        where T : notnull where TError : notnull where TNewError : notnull
    {
        if (result.IsOk) return new(Result<T, TNewError>.Ok(result._value!));
        if (result.IsError) return recover(result._error!);
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Async <c>OrElse</c> with a <see cref="Task{TResult}"/> callback.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(this Result<T, TError> result, Func<TError, Task<Result<T, TNewError>>> recover)
        where T : notnull where TError : notnull where TNewError : notnull
    {
        if (result.IsOk) return new(Result<T, TNewError>.Ok(result._value!));
        if (result.IsError) return new(recover(result._error!));
        throw ResultGuard.NotInitialized();
    }

    // ---------- Inspect / InspectError ----------

    /// <summary>Async <c>Inspect</c>: runs <paramref name="action"/> on the value.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(this Result<T, TError> result, Func<T, ValueTask> action)
        where T : notnull where TError : notnull
        => result.IsOk ? Returning(action(result._value!), result) : new(result);

    /// <summary>Async <c>Inspect</c> with a <see cref="Task"/> callback.</summary>
    public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(this Result<T, TError> result, Func<T, Task> action)
        where T : notnull where TError : notnull
        => result.IsOk ? Returning(new ValueTask(action(result._value!)), result) : new(result);

    /// <summary>Async <c>InspectError</c>: runs <paramref name="action"/> on the error.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(this Result<T, TError> result, Func<TError, ValueTask> action)
        where T : notnull where TError : notnull
        => result.IsError ? Returning(action(result._error!), result) : new(result);

    /// <summary>Async <c>InspectError</c> with a <see cref="Task"/> callback.</summary>
    public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(this Result<T, TError> result, Func<TError, Task> action)
        where T : notnull where TError : notnull
        => result.IsError ? Returning(new ValueTask(action(result._error!)), result) : new(result);

    // ---------- UnwrapOrElse / Match ----------

    /// <summary>Async <c>UnwrapOrElse</c>: returns the value, or computes one from the error.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    [OverloadResolutionPriority(1)]
    public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this Result<T, TError> result, Func<TError, ValueTask<T>> defaultValue)
        where T : notnull where TError : notnull
    {
        if (result.IsOk) return new(result._value!);
        if (result.IsError) return defaultValue(result._error!);
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Async <c>UnwrapOrElse</c> with a <see cref="Task{TResult}"/> callback.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this Result<T, TError> result, Func<TError, Task<T>> defaultValue)
        where T : notnull where TError : notnull
    {
        if (result.IsOk) return new(result._value!);
        if (result.IsError) return new(defaultValue(result._error!));
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Async <c>Match</c>: returns the task of the callback for the current case.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    [OverloadResolutionPriority(1)]
    public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this Result<T, TError> result, Func<T, ValueTask<TResult>> ok, Func<TError, ValueTask<TResult>> error)
        where T : notnull where TError : notnull
        => result.Match(ok, error);

    /// <summary>Async <c>Match</c> with <see cref="Task{TResult}"/> callbacks.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static Task<TResult> MatchAsync<T, TError, TResult>(this Result<T, TError> result, Func<T, Task<TResult>> ok, Func<TError, Task<TResult>> error)
        where T : notnull where TError : notnull
        => result.Match(ok, error);

    // ---------- Shared ----------

    private static ValueTask<Result<TNew, TError>> AsOk<TNew, TError>(ValueTask<TNew> pending)
        where TError : notnull where TNew : notnull
    {
        if (pending.IsCompletedSuccessfully) return new(Result<TNew, TError>.Ok(pending.Result));
        return Await(pending);

        static async ValueTask<Result<TNew, TError>> Await(ValueTask<TNew> pending)
            => Result<TNew, TError>.Ok(await pending.ConfigureAwait(false));
    }

    private static ValueTask<Result<T, TNewError>> AsError<T, TNewError>(ValueTask<TNewError> pending)
        where T : notnull where TNewError : notnull
    {
        if (pending.IsCompletedSuccessfully) return new(Result<T, TNewError>.Error(pending.Result));
        return Await(pending);

        static async ValueTask<Result<T, TNewError>> Await(ValueTask<TNewError> pending)
            => Result<T, TNewError>.Error(await pending.ConfigureAwait(false));
    }

    private static ValueTask<Result<T, TError>> Returning<T, TError>(ValueTask pending, Result<T, TError> result)
        where T : notnull where TError : notnull
    {
        if (pending.IsCompletedSuccessfully) return new(result);
        return Await(pending, result);

        static async ValueTask<Result<T, TError>> Await(ValueTask pending, Result<T, TError> result)
        {
            await pending.ConfigureAwait(false);
            return result;
        }
    }
}
