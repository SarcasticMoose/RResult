using System.Runtime.CompilerServices;
using RResults.Results;

namespace RResults.Extensions.Functional.Results.Async;

/// <summary>
/// Result operations on <c>ValueTask&lt;Result&lt;T, TError&gt;&gt;</c> and <c>Task&lt;Result&lt;T, TError&gt;&gt;</c>,
/// chainable without awaiting each step.
/// </summary>
/// <remarks>
/// A completed source is handed straight to the sync method (or to <see cref="ResultAsyncExtensions"/>),
/// so it does not allocate. Only a source that is still running awaits, in one small state machine.
/// The <c>Task</c> overloads wrap the task in a <c>ValueTask</c> (no allocation) and forward.
/// </remarks>
public static class TaskResultExtensions
{
    /// <summary>Awaits the result, then <c>Map</c>.</summary>
    public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(this ValueTask<Result<T, TError>> task, Func<T, TNew> map)
        where T : notnull where TError : notnull where TNew : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.Map(map)) : Uninitialized<Result<TNew, TError>>();
        return Await(task, map);
        static async ValueTask<Result<TNew, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, TNew> map)
            => (await task.ConfigureAwait(false)).Map(map);
    }

    /// <summary>Awaits the result, then <c>MapAsync</c>.</summary>
    public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(this ValueTask<Result<T, TError>> task, Func<T, Task<TNew>> map)
        where T : notnull where TError : notnull where TNew : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.MapAsync(map) : Uninitialized<Result<TNew, TError>>();
        return Await(task, map);
        static async ValueTask<Result<TNew, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, Task<TNew>> map)
            => await (await task.ConfigureAwait(false)).MapAsync(map).ConfigureAwait(false);
    }

    /// <summary>Awaits the result, then <c>MapAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(this ValueTask<Result<T, TError>> task, Func<T, ValueTask<TNew>> map)
        where T : notnull where TError : notnull where TNew : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.MapAsync(map) : Uninitialized<Result<TNew, TError>>();
        return Await(task, map);
        static async ValueTask<Result<TNew, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, ValueTask<TNew>> map)
            => await (await task.ConfigureAwait(false)).MapAsync(map).ConfigureAwait(false);
    }

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>MapAsync</c>.</summary>
    public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(this Task<Result<T, TError>> task, Func<T, TNew> map)
        where T : notnull where TError : notnull where TNew : notnull
        => new ValueTask<Result<T, TError>>(task).MapAsync(map);

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>MapAsync</c>.</summary>
    public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(this Task<Result<T, TError>> task, Func<T, Task<TNew>> map)
        where T : notnull where TError : notnull where TNew : notnull
        => new ValueTask<Result<T, TError>>(task).MapAsync(map);

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>MapAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(this Task<Result<T, TError>> task, Func<T, ValueTask<TNew>> map)
        where T : notnull where TError : notnull where TNew : notnull
        => new ValueTask<Result<T, TError>>(task).MapAsync(map);

    /// <summary>Awaits the result, then <c>MapError</c>.</summary>
    public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(this ValueTask<Result<T, TError>> task, Func<TError, TNewError> map)
        where T : notnull where TError : notnull where TNewError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.MapError(map)) : Uninitialized<Result<T, TNewError>>();
        return Await(task, map);
        static async ValueTask<Result<T, TNewError>> Await(ValueTask<Result<T, TError>> task, Func<TError, TNewError> map)
            => (await task.ConfigureAwait(false)).MapError(map);
    }

    /// <summary>Awaits the result, then <c>MapErrorAsync</c>.</summary>
    public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(this ValueTask<Result<T, TError>> task, Func<TError, Task<TNewError>> map)
        where T : notnull where TError : notnull where TNewError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.MapErrorAsync(map) : Uninitialized<Result<T, TNewError>>();
        return Await(task, map);
        static async ValueTask<Result<T, TNewError>> Await(ValueTask<Result<T, TError>> task, Func<TError, Task<TNewError>> map)
            => await (await task.ConfigureAwait(false)).MapErrorAsync(map).ConfigureAwait(false);
    }

    /// <summary>Awaits the result, then <c>MapErrorAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(this ValueTask<Result<T, TError>> task, Func<TError, ValueTask<TNewError>> map)
        where T : notnull where TError : notnull where TNewError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.MapErrorAsync(map) : Uninitialized<Result<T, TNewError>>();
        return Await(task, map);
        static async ValueTask<Result<T, TNewError>> Await(ValueTask<Result<T, TError>> task, Func<TError, ValueTask<TNewError>> map)
            => await (await task.ConfigureAwait(false)).MapErrorAsync(map).ConfigureAwait(false);
    }

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>MapErrorAsync</c>.</summary>
    public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(this Task<Result<T, TError>> task, Func<TError, TNewError> map)
        where T : notnull where TError : notnull where TNewError : notnull
        => new ValueTask<Result<T, TError>>(task).MapErrorAsync(map);

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>MapErrorAsync</c>.</summary>
    public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(this Task<Result<T, TError>> task, Func<TError, Task<TNewError>> map)
        where T : notnull where TError : notnull where TNewError : notnull
        => new ValueTask<Result<T, TError>>(task).MapErrorAsync(map);

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>MapErrorAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(this Task<Result<T, TError>> task, Func<TError, ValueTask<TNewError>> map)
        where T : notnull where TError : notnull where TNewError : notnull
        => new ValueTask<Result<T, TError>>(task).MapErrorAsync(map);

    /// <summary>Awaits the result, then <c>AndThen</c>.</summary>
    public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(this ValueTask<Result<T, TError>> task, Func<T, Result<TNew, TError>> next)
        where T : notnull where TError : notnull where TNew : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.AndThen(next)) : Uninitialized<Result<TNew, TError>>();
        return Await(task, next);
        static async ValueTask<Result<TNew, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, Result<TNew, TError>> next)
            => (await task.ConfigureAwait(false)).AndThen(next);
    }

    /// <summary>Awaits the result, then <c>AndThenAsync</c>.</summary>
    public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(this ValueTask<Result<T, TError>> task, Func<T, Task<Result<TNew, TError>>> next)
        where T : notnull where TError : notnull where TNew : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.AndThenAsync(next) : Uninitialized<Result<TNew, TError>>();
        return Await(task, next);
        static async ValueTask<Result<TNew, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, Task<Result<TNew, TError>>> next)
            => await (await task.ConfigureAwait(false)).AndThenAsync(next).ConfigureAwait(false);
    }

    /// <summary>Awaits the result, then <c>AndThenAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(this ValueTask<Result<T, TError>> task, Func<T, ValueTask<Result<TNew, TError>>> next)
        where T : notnull where TError : notnull where TNew : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.AndThenAsync(next) : Uninitialized<Result<TNew, TError>>();
        return Await(task, next);
        static async ValueTask<Result<TNew, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, ValueTask<Result<TNew, TError>>> next)
            => await (await task.ConfigureAwait(false)).AndThenAsync(next).ConfigureAwait(false);
    }

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>AndThenAsync</c>.</summary>
    public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(this Task<Result<T, TError>> task, Func<T, Result<TNew, TError>> next)
        where T : notnull where TError : notnull where TNew : notnull
        => new ValueTask<Result<T, TError>>(task).AndThenAsync(next);

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>AndThenAsync</c>.</summary>
    public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(this Task<Result<T, TError>> task, Func<T, Task<Result<TNew, TError>>> next)
        where T : notnull where TError : notnull where TNew : notnull
        => new ValueTask<Result<T, TError>>(task).AndThenAsync(next);

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>AndThenAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(this Task<Result<T, TError>> task, Func<T, ValueTask<Result<TNew, TError>>> next)
        where T : notnull where TError : notnull where TNew : notnull
        => new ValueTask<Result<T, TError>>(task).AndThenAsync(next);

    /// <summary>Awaits the result, then <c>OrElse</c>.</summary>
    public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(this ValueTask<Result<T, TError>> task, Func<TError, Result<T, TNewError>> recover)
        where T : notnull where TError : notnull where TNewError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.OrElse(recover)) : Uninitialized<Result<T, TNewError>>();
        return Await(task, recover);
        static async ValueTask<Result<T, TNewError>> Await(ValueTask<Result<T, TError>> task, Func<TError, Result<T, TNewError>> recover)
            => (await task.ConfigureAwait(false)).OrElse(recover);
    }

    /// <summary>Awaits the result, then <c>OrElseAsync</c>.</summary>
    public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(this ValueTask<Result<T, TError>> task, Func<TError, Task<Result<T, TNewError>>> recover)
        where T : notnull where TError : notnull where TNewError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.OrElseAsync(recover) : Uninitialized<Result<T, TNewError>>();
        return Await(task, recover);
        static async ValueTask<Result<T, TNewError>> Await(ValueTask<Result<T, TError>> task, Func<TError, Task<Result<T, TNewError>>> recover)
            => await (await task.ConfigureAwait(false)).OrElseAsync(recover).ConfigureAwait(false);
    }

    /// <summary>Awaits the result, then <c>OrElseAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(this ValueTask<Result<T, TError>> task, Func<TError, ValueTask<Result<T, TNewError>>> recover)
        where T : notnull where TError : notnull where TNewError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.OrElseAsync(recover) : Uninitialized<Result<T, TNewError>>();
        return Await(task, recover);
        static async ValueTask<Result<T, TNewError>> Await(ValueTask<Result<T, TError>> task, Func<TError, ValueTask<Result<T, TNewError>>> recover)
            => await (await task.ConfigureAwait(false)).OrElseAsync(recover).ConfigureAwait(false);
    }

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>OrElseAsync</c>.</summary>
    public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(this Task<Result<T, TError>> task, Func<TError, Result<T, TNewError>> recover)
        where T : notnull where TError : notnull where TNewError : notnull
        => new ValueTask<Result<T, TError>>(task).OrElseAsync(recover);

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>OrElseAsync</c>.</summary>
    public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(this Task<Result<T, TError>> task, Func<TError, Task<Result<T, TNewError>>> recover)
        where T : notnull where TError : notnull where TNewError : notnull
        => new ValueTask<Result<T, TError>>(task).OrElseAsync(recover);

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>OrElseAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(this Task<Result<T, TError>> task, Func<TError, ValueTask<Result<T, TNewError>>> recover)
        where T : notnull where TError : notnull where TNewError : notnull
        => new ValueTask<Result<T, TError>>(task).OrElseAsync(recover);

    /// <summary>Awaits the result, then <c>Inspect</c>.</summary>
    public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(this ValueTask<Result<T, TError>> task, Action<T> action)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return new(task.Result.Inspect(action));
        return Await(task, action);
        static async ValueTask<Result<T, TError>> Await(ValueTask<Result<T, TError>> task, Action<T> action)
            => (await task.ConfigureAwait(false)).Inspect(action);
    }

    /// <summary>Awaits the result, then <c>InspectAsync</c>.</summary>
    public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(this ValueTask<Result<T, TError>> task, Func<T, Task> action)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result.InspectAsync(action);
        return Await(task, action);
        static async ValueTask<Result<T, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, Task> action)
            => await (await task.ConfigureAwait(false)).InspectAsync(action).ConfigureAwait(false);
    }

    /// <summary>Awaits the result, then <c>InspectAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(this ValueTask<Result<T, TError>> task, Func<T, ValueTask> action)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result.InspectAsync(action);
        return Await(task, action);
        static async ValueTask<Result<T, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, ValueTask> action)
            => await (await task.ConfigureAwait(false)).InspectAsync(action).ConfigureAwait(false);
    }

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>InspectAsync</c>.</summary>
    public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(this Task<Result<T, TError>> task, Action<T> action)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).InspectAsync(action);

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>InspectAsync</c>.</summary>
    public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(this Task<Result<T, TError>> task, Func<T, Task> action)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).InspectAsync(action);

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>InspectAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(this Task<Result<T, TError>> task, Func<T, ValueTask> action)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).InspectAsync(action);

    /// <summary>Awaits the result, then <c>InspectError</c>.</summary>
    public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(this ValueTask<Result<T, TError>> task, Action<TError> action)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return new(task.Result.InspectError(action));
        return Await(task, action);
        static async ValueTask<Result<T, TError>> Await(ValueTask<Result<T, TError>> task, Action<TError> action)
            => (await task.ConfigureAwait(false)).InspectError(action);
    }

    /// <summary>Awaits the result, then <c>InspectErrorAsync</c>.</summary>
    public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(this ValueTask<Result<T, TError>> task, Func<TError, Task> action)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result.InspectErrorAsync(action);
        return Await(task, action);
        static async ValueTask<Result<T, TError>> Await(ValueTask<Result<T, TError>> task, Func<TError, Task> action)
            => await (await task.ConfigureAwait(false)).InspectErrorAsync(action).ConfigureAwait(false);
    }

    /// <summary>Awaits the result, then <c>InspectErrorAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(this ValueTask<Result<T, TError>> task, Func<TError, ValueTask> action)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result.InspectErrorAsync(action);
        return Await(task, action);
        static async ValueTask<Result<T, TError>> Await(ValueTask<Result<T, TError>> task, Func<TError, ValueTask> action)
            => await (await task.ConfigureAwait(false)).InspectErrorAsync(action).ConfigureAwait(false);
    }

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>InspectErrorAsync</c>.</summary>
    public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(this Task<Result<T, TError>> task, Action<TError> action)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).InspectErrorAsync(action);

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>InspectErrorAsync</c>.</summary>
    public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(this Task<Result<T, TError>> task, Func<TError, Task> action)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).InspectErrorAsync(action);

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>InspectErrorAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(this Task<Result<T, TError>> task, Func<TError, ValueTask> action)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).InspectErrorAsync(action);

    /// <summary>Awaits the result, then <c>UnwrapOr</c>.</summary>
    public static ValueTask<T> UnwrapOrAsync<T, TError>(this ValueTask<Result<T, TError>> task, T defaultValue)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.UnwrapOr(defaultValue)) : Uninitialized<T>();
        return Await(task, defaultValue);
        static async ValueTask<T> Await(ValueTask<Result<T, TError>> task, T defaultValue)
            => (await task.ConfigureAwait(false)).UnwrapOr(defaultValue);
    }

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>UnwrapOrAsync</c>.</summary>
    public static ValueTask<T> UnwrapOrAsync<T, TError>(this Task<Result<T, TError>> task, T defaultValue)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).UnwrapOrAsync(defaultValue);

    /// <summary>Awaits the result, then <c>UnwrapOrElse</c>.</summary>
    public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this ValueTask<Result<T, TError>> task, Func<TError, T> defaultValue)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.UnwrapOrElse(defaultValue)) : Uninitialized<T>();
        return Await(task, defaultValue);
        static async ValueTask<T> Await(ValueTask<Result<T, TError>> task, Func<TError, T> defaultValue)
            => (await task.ConfigureAwait(false)).UnwrapOrElse(defaultValue);
    }

    /// <summary>Awaits the result, then <c>UnwrapOrElseAsync</c>.</summary>
    public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this ValueTask<Result<T, TError>> task, Func<TError, Task<T>> defaultValue)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.UnwrapOrElseAsync(defaultValue) : Uninitialized<T>();
        return Await(task, defaultValue);
        static async ValueTask<T> Await(ValueTask<Result<T, TError>> task, Func<TError, Task<T>> defaultValue)
            => await (await task.ConfigureAwait(false)).UnwrapOrElseAsync(defaultValue).ConfigureAwait(false);
    }

    /// <summary>Awaits the result, then <c>UnwrapOrElseAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this ValueTask<Result<T, TError>> task, Func<TError, ValueTask<T>> defaultValue)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.UnwrapOrElseAsync(defaultValue) : Uninitialized<T>();
        return Await(task, defaultValue);
        static async ValueTask<T> Await(ValueTask<Result<T, TError>> task, Func<TError, ValueTask<T>> defaultValue)
            => await (await task.ConfigureAwait(false)).UnwrapOrElseAsync(defaultValue).ConfigureAwait(false);
    }

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>UnwrapOrElseAsync</c>.</summary>
    public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this Task<Result<T, TError>> task, Func<TError, T> defaultValue)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).UnwrapOrElseAsync(defaultValue);

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>UnwrapOrElseAsync</c>.</summary>
    public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this Task<Result<T, TError>> task, Func<TError, Task<T>> defaultValue)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).UnwrapOrElseAsync(defaultValue);

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>UnwrapOrElseAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this Task<Result<T, TError>> task, Func<TError, ValueTask<T>> defaultValue)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).UnwrapOrElseAsync(defaultValue);

    /// <summary>Awaits the result, then <c>Match</c>.</summary>
    public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this ValueTask<Result<T, TError>> task, Func<T, TResult> ok, Func<TError, TResult> error)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.Match(ok, error)) : Uninitialized<TResult>();
        return Await(task, ok, error);
        static async ValueTask<TResult> Await(ValueTask<Result<T, TError>> task, Func<T, TResult> ok, Func<TError, TResult> error)
            => (await task.ConfigureAwait(false)).Match(ok, error);
    }

    /// <summary>Awaits the result, then <c>MatchAsync</c>.</summary>
    public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this ValueTask<Result<T, TError>> task, Func<T, Task<TResult>> ok, Func<TError, Task<TResult>> error)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.Match(ok, error)) : Uninitialized<TResult>();
        return Await(task, ok, error);
        static async ValueTask<TResult> Await(ValueTask<Result<T, TError>> task, Func<T, Task<TResult>> ok, Func<TError, Task<TResult>> error)
            => await (await task.ConfigureAwait(false)).Match(ok, error).ConfigureAwait(false);
    }

    /// <summary>Awaits the result, then <c>MatchAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this ValueTask<Result<T, TError>> task, Func<T, ValueTask<TResult>> ok, Func<TError, ValueTask<TResult>> error)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.Match(ok, error) : Uninitialized<TResult>();
        return Await(task, ok, error);
        static async ValueTask<TResult> Await(ValueTask<Result<T, TError>> task, Func<T, ValueTask<TResult>> ok, Func<TError, ValueTask<TResult>> error)
            => await (await task.ConfigureAwait(false)).Match(ok, error).ConfigureAwait(false);
    }

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>MatchAsync</c>.</summary>
    public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this Task<Result<T, TError>> task, Func<T, TResult> ok, Func<TError, TResult> error)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).MatchAsync(ok, error);

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>MatchAsync</c>.</summary>
    public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this Task<Result<T, TError>> task, Func<T, Task<TResult>> ok, Func<TError, Task<TResult>> error)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).MatchAsync(ok, error);

    /// <summary>Wraps the task in a <c>ValueTask</c>, then <c>MatchAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this Task<Result<T, TError>> task, Func<T, ValueTask<TResult>> ok, Func<TError, ValueTask<TResult>> error)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).MatchAsync(ok, error);

    /// <summary>A faulted task for a <c>default</c> result, so the exception surfaces on <c>await</c> as on the slow path.</summary>
    private static ValueTask<TResult> Uninitialized<TResult>() => new(Task.FromException<TResult>(ResultGuard.NotInitialized()));
}
