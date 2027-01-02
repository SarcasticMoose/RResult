using System.Runtime.CompilerServices;
using RResults.Results;

namespace RResults.Extensions.Functional.Results.Async;

/// <summary>
/// LINQ query syntax for async results; sources and steps may be <c>Task</c>, <c>ValueTask</c> or sync.
/// Each step produces a <c>ValueTask</c> and uses no closures, so a query allocates only when a step is truly asynchronous.
/// </summary>
public static class AsyncLinqExtensions
{
    /// <summary>Async source, sync projection.</summary>
    public static ValueTask<Result<TNew, TError>> Select<T, TError, TNew>(this ValueTask<Result<T, TError>> task, Func<T, TNew> selector)
        where T : notnull where TError : notnull where TNew : notnull
        => task.MapAsync(selector);

    /// <summary>Task source, sync projection.</summary>
    public static ValueTask<Result<TNew, TError>> Select<T, TError, TNew>(this Task<Result<T, TError>> task, Func<T, TNew> selector)
        where T : notnull where TError : notnull where TNew : notnull
        => new ValueTask<Result<T, TError>>(task).MapAsync(selector);

    /// <summary>Sync source, async next step.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<TNew, TError>> SelectMany<T, TError, TNext, TNew>(
        this Result<T, TError> result, Func<T, ValueTask<Result<TNext, TError>>> next, Func<T, TNext, TNew> projector)
        where T : notnull where TError : notnull where TNext : notnull where TNew : notnull
    {
        if (result.IsOk) return Project(result._value!, next(result._value!), projector);
        if (result.IsError) return new(Result<TNew, TError>.Error(result._error!));
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Sync source, async next step.</summary>
    public static ValueTask<Result<TNew, TError>> SelectMany<T, TError, TNext, TNew>(
        this Result<T, TError> result, Func<T, Task<Result<TNext, TError>>> next, Func<T, TNext, TNew> projector)
        where T : notnull where TError : notnull where TNext : notnull where TNew : notnull
    {
        if (result.IsOk) return Project(result._value!, new ValueTask<Result<TNext, TError>>(next(result._value!)), projector);
        if (result.IsError) return new(Result<TNew, TError>.Error(result._error!));
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Async source, sync next step.</summary>
    public static ValueTask<Result<TNew, TError>> SelectMany<T, TError, TNext, TNew>(
        this ValueTask<Result<T, TError>> task, Func<T, Result<TNext, TError>> next, Func<T, TNext, TNew> projector)
        where T : notnull where TError : notnull where TNext : notnull where TNew : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.SelectMany(next, projector)) : Uninitialized<Result<TNew, TError>>();
        return Await(task, next, projector);
        static async ValueTask<Result<TNew, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, Result<TNext, TError>> next, Func<T, TNext, TNew> projector)
            => (await task.ConfigureAwait(false)).SelectMany(next, projector);
    }

    /// <summary>Async source, async next step.</summary>
    public static ValueTask<Result<TNew, TError>> SelectMany<T, TError, TNext, TNew>(
        this ValueTask<Result<T, TError>> task, Func<T, Task<Result<TNext, TError>>> next, Func<T, TNext, TNew> projector)
        where T : notnull where TError : notnull where TNext : notnull where TNew : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.SelectMany(next, projector) : Uninitialized<Result<TNew, TError>>();
        return Await(task, next, projector);
        static async ValueTask<Result<TNew, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, Task<Result<TNext, TError>>> next, Func<T, TNext, TNew> projector)
            => await (await task.ConfigureAwait(false)).SelectMany(next, projector).ConfigureAwait(false);
    }

    /// <summary>Async source, async next step.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<TNew, TError>> SelectMany<T, TError, TNext, TNew>(
        this ValueTask<Result<T, TError>> task, Func<T, ValueTask<Result<TNext, TError>>> next, Func<T, TNext, TNew> projector)
        where T : notnull where TError : notnull where TNext : notnull where TNew : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.SelectMany(next, projector) : Uninitialized<Result<TNew, TError>>();
        return Await(task, next, projector);
        static async ValueTask<Result<TNew, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, ValueTask<Result<TNext, TError>>> next, Func<T, TNext, TNew> projector)
            => await (await task.ConfigureAwait(false)).SelectMany(next, projector).ConfigureAwait(false);
    }

    /// <summary>Task source, sync next step.</summary>
    public static ValueTask<Result<TNew, TError>> SelectMany<T, TError, TNext, TNew>(
        this Task<Result<T, TError>> task, Func<T, Result<TNext, TError>> next, Func<T, TNext, TNew> projector)
        where T : notnull where TError : notnull where TNext : notnull where TNew : notnull
        => new ValueTask<Result<T, TError>>(task).SelectMany(next, projector);

    /// <summary>Task source, async next step.</summary>
    public static ValueTask<Result<TNew, TError>> SelectMany<T, TError, TNext, TNew>(
        this Task<Result<T, TError>> task, Func<T, Task<Result<TNext, TError>>> next, Func<T, TNext, TNew> projector)
        where T : notnull where TError : notnull where TNext : notnull where TNew : notnull
        => new ValueTask<Result<T, TError>>(task).SelectMany(next, projector);

    /// <summary>Task source, async next step.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<TNew, TError>> SelectMany<T, TError, TNext, TNew>(
        this Task<Result<T, TError>> task, Func<T, ValueTask<Result<TNext, TError>>> next, Func<T, TNext, TNew> projector)
        where T : notnull where TError : notnull where TNext : notnull where TNew : notnull
        => new ValueTask<Result<T, TError>>(task).SelectMany(next, projector);

    private static ValueTask<Result<TNew, TError>> Project<T, TError, TNext, TNew>(
        T value, ValueTask<Result<TNext, TError>> pending, Func<T, TNext, TNew> projector)
        where T : notnull where TError : notnull where TNext : notnull where TNew : notnull
    {
        if (pending.IsCompletedSuccessfully) return new(Combine(value, pending.Result, projector));
        return Await(value, pending, projector);
        static async ValueTask<Result<TNew, TError>> Await(T value, ValueTask<Result<TNext, TError>> pending, Func<T, TNext, TNew> projector)
            => Combine(value, await pending.ConfigureAwait(false), projector);
    }

    private static Result<TNew, TError> Combine<T, TError, TNext, TNew>(T value, Result<TNext, TError> next, Func<T, TNext, TNew> projector)
        where T : notnull where TError : notnull where TNext : notnull where TNew : notnull
    {
        if (next.IsOk) return Result<TNew, TError>.Ok(projector(value, next._value!));
        if (next.IsError) return Result<TNew, TError>.Error(next._error!);
        throw ResultGuard.NotInitialized();
    }

    /// <summary>A faulted task for a <c>default</c> result, so the exception surfaces on <c>await</c> as on the slow path.</summary>
    private static ValueTask<TResult> Uninitialized<TResult>() => new(Task.FromException<TResult>(ResultGuard.NotInitialized()));
}
