using System.Runtime.CompilerServices;
using RResult.Results;

namespace RResult.Extensions.Functional.Results;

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
    // ---------- Map ----------

    public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(this ValueTask<Result<T, TError>> task, Func<T, TNew> map)
        where T : notnull where TError : notnull where TNew : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.Map(map)) : Uninitialized<Result<TNew, TError>>();
        return Await(task, map);
        static async ValueTask<Result<TNew, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, TNew> map)
            => (await task.ConfigureAwait(false)).Map(map);
    }

    public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(this ValueTask<Result<T, TError>> task, Func<T, Task<TNew>> map)
        where T : notnull where TError : notnull where TNew : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.MapAsync(map) : Uninitialized<Result<TNew, TError>>();
        return Await(task, map);
        static async ValueTask<Result<TNew, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, Task<TNew>> map)
            => await (await task.ConfigureAwait(false)).MapAsync(map).ConfigureAwait(false);
    }

    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(this ValueTask<Result<T, TError>> task, Func<T, ValueTask<TNew>> map)
        where T : notnull where TError : notnull where TNew : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.MapAsync(map) : Uninitialized<Result<TNew, TError>>();
        return Await(task, map);
        static async ValueTask<Result<TNew, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, ValueTask<TNew>> map)
            => await (await task.ConfigureAwait(false)).MapAsync(map).ConfigureAwait(false);
    }

    public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(this Task<Result<T, TError>> task, Func<T, TNew> map)
        where T : notnull where TError : notnull where TNew : notnull
        => new ValueTask<Result<T, TError>>(task).MapAsync(map);

    public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(this Task<Result<T, TError>> task, Func<T, Task<TNew>> map)
        where T : notnull where TError : notnull where TNew : notnull
        => new ValueTask<Result<T, TError>>(task).MapAsync(map);

    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<TNew, TError>> MapAsync<T, TError, TNew>(this Task<Result<T, TError>> task, Func<T, ValueTask<TNew>> map)
        where T : notnull where TError : notnull where TNew : notnull
        => new ValueTask<Result<T, TError>>(task).MapAsync(map);

    // ---------- MapError ----------

    public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(this ValueTask<Result<T, TError>> task, Func<TError, TNewError> map)
        where T : notnull where TError : notnull where TNewError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.MapError(map)) : Uninitialized<Result<T, TNewError>>();
        return Await(task, map);
        static async ValueTask<Result<T, TNewError>> Await(ValueTask<Result<T, TError>> task, Func<TError, TNewError> map)
            => (await task.ConfigureAwait(false)).MapError(map);
    }

    public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(this ValueTask<Result<T, TError>> task, Func<TError, Task<TNewError>> map)
        where T : notnull where TError : notnull where TNewError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.MapErrorAsync(map) : Uninitialized<Result<T, TNewError>>();
        return Await(task, map);
        static async ValueTask<Result<T, TNewError>> Await(ValueTask<Result<T, TError>> task, Func<TError, Task<TNewError>> map)
            => await (await task.ConfigureAwait(false)).MapErrorAsync(map).ConfigureAwait(false);
    }

    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(this ValueTask<Result<T, TError>> task, Func<TError, ValueTask<TNewError>> map)
        where T : notnull where TError : notnull where TNewError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.MapErrorAsync(map) : Uninitialized<Result<T, TNewError>>();
        return Await(task, map);
        static async ValueTask<Result<T, TNewError>> Await(ValueTask<Result<T, TError>> task, Func<TError, ValueTask<TNewError>> map)
            => await (await task.ConfigureAwait(false)).MapErrorAsync(map).ConfigureAwait(false);
    }

    public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(this Task<Result<T, TError>> task, Func<TError, TNewError> map)
        where T : notnull where TError : notnull where TNewError : notnull
        => new ValueTask<Result<T, TError>>(task).MapErrorAsync(map);

    public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(this Task<Result<T, TError>> task, Func<TError, Task<TNewError>> map)
        where T : notnull where TError : notnull where TNewError : notnull
        => new ValueTask<Result<T, TError>>(task).MapErrorAsync(map);

    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TNewError>> MapErrorAsync<T, TError, TNewError>(this Task<Result<T, TError>> task, Func<TError, ValueTask<TNewError>> map)
        where T : notnull where TError : notnull where TNewError : notnull
        => new ValueTask<Result<T, TError>>(task).MapErrorAsync(map);

    // ---------- AndThen ----------

    public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(this ValueTask<Result<T, TError>> task, Func<T, Result<TNew, TError>> next)
        where T : notnull where TError : notnull where TNew : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.AndThen(next)) : Uninitialized<Result<TNew, TError>>();
        return Await(task, next);
        static async ValueTask<Result<TNew, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, Result<TNew, TError>> next)
            => (await task.ConfigureAwait(false)).AndThen(next);
    }

    public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(this ValueTask<Result<T, TError>> task, Func<T, Task<Result<TNew, TError>>> next)
        where T : notnull where TError : notnull where TNew : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.AndThenAsync(next) : Uninitialized<Result<TNew, TError>>();
        return Await(task, next);
        static async ValueTask<Result<TNew, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, Task<Result<TNew, TError>>> next)
            => await (await task.ConfigureAwait(false)).AndThenAsync(next).ConfigureAwait(false);
    }

    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(this ValueTask<Result<T, TError>> task, Func<T, ValueTask<Result<TNew, TError>>> next)
        where T : notnull where TError : notnull where TNew : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.AndThenAsync(next) : Uninitialized<Result<TNew, TError>>();
        return Await(task, next);
        static async ValueTask<Result<TNew, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, ValueTask<Result<TNew, TError>>> next)
            => await (await task.ConfigureAwait(false)).AndThenAsync(next).ConfigureAwait(false);
    }

    public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(this Task<Result<T, TError>> task, Func<T, Result<TNew, TError>> next)
        where T : notnull where TError : notnull where TNew : notnull
        => new ValueTask<Result<T, TError>>(task).AndThenAsync(next);

    public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(this Task<Result<T, TError>> task, Func<T, Task<Result<TNew, TError>>> next)
        where T : notnull where TError : notnull where TNew : notnull
        => new ValueTask<Result<T, TError>>(task).AndThenAsync(next);

    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<TNew, TError>> AndThenAsync<T, TError, TNew>(this Task<Result<T, TError>> task, Func<T, ValueTask<Result<TNew, TError>>> next)
        where T : notnull where TError : notnull where TNew : notnull
        => new ValueTask<Result<T, TError>>(task).AndThenAsync(next);

    // ---------- OrElse ----------

    public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(this ValueTask<Result<T, TError>> task, Func<TError, Result<T, TNewError>> recover)
        where T : notnull where TError : notnull where TNewError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.OrElse(recover)) : Uninitialized<Result<T, TNewError>>();
        return Await(task, recover);
        static async ValueTask<Result<T, TNewError>> Await(ValueTask<Result<T, TError>> task, Func<TError, Result<T, TNewError>> recover)
            => (await task.ConfigureAwait(false)).OrElse(recover);
    }

    public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(this ValueTask<Result<T, TError>> task, Func<TError, Task<Result<T, TNewError>>> recover)
        where T : notnull where TError : notnull where TNewError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.OrElseAsync(recover) : Uninitialized<Result<T, TNewError>>();
        return Await(task, recover);
        static async ValueTask<Result<T, TNewError>> Await(ValueTask<Result<T, TError>> task, Func<TError, Task<Result<T, TNewError>>> recover)
            => await (await task.ConfigureAwait(false)).OrElseAsync(recover).ConfigureAwait(false);
    }

    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(this ValueTask<Result<T, TError>> task, Func<TError, ValueTask<Result<T, TNewError>>> recover)
        where T : notnull where TError : notnull where TNewError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.OrElseAsync(recover) : Uninitialized<Result<T, TNewError>>();
        return Await(task, recover);
        static async ValueTask<Result<T, TNewError>> Await(ValueTask<Result<T, TError>> task, Func<TError, ValueTask<Result<T, TNewError>>> recover)
            => await (await task.ConfigureAwait(false)).OrElseAsync(recover).ConfigureAwait(false);
    }

    public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(this Task<Result<T, TError>> task, Func<TError, Result<T, TNewError>> recover)
        where T : notnull where TError : notnull where TNewError : notnull
        => new ValueTask<Result<T, TError>>(task).OrElseAsync(recover);

    public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(this Task<Result<T, TError>> task, Func<TError, Task<Result<T, TNewError>>> recover)
        where T : notnull where TError : notnull where TNewError : notnull
        => new ValueTask<Result<T, TError>>(task).OrElseAsync(recover);

    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TNewError>> OrElseAsync<T, TError, TNewError>(this Task<Result<T, TError>> task, Func<TError, ValueTask<Result<T, TNewError>>> recover)
        where T : notnull where TError : notnull where TNewError : notnull
        => new ValueTask<Result<T, TError>>(task).OrElseAsync(recover);

    // ---------- Inspect ----------

    public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(this ValueTask<Result<T, TError>> task, Action<T> action)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return new(task.Result.Inspect(action));
        return Await(task, action);
        static async ValueTask<Result<T, TError>> Await(ValueTask<Result<T, TError>> task, Action<T> action)
            => (await task.ConfigureAwait(false)).Inspect(action);
    }

    public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(this ValueTask<Result<T, TError>> task, Func<T, Task> action)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result.InspectAsync(action);
        return Await(task, action);
        static async ValueTask<Result<T, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, Task> action)
            => await (await task.ConfigureAwait(false)).InspectAsync(action).ConfigureAwait(false);
    }

    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(this ValueTask<Result<T, TError>> task, Func<T, ValueTask> action)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result.InspectAsync(action);
        return Await(task, action);
        static async ValueTask<Result<T, TError>> Await(ValueTask<Result<T, TError>> task, Func<T, ValueTask> action)
            => await (await task.ConfigureAwait(false)).InspectAsync(action).ConfigureAwait(false);
    }

    public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(this Task<Result<T, TError>> task, Action<T> action)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).InspectAsync(action);

    public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(this Task<Result<T, TError>> task, Func<T, Task> action)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).InspectAsync(action);

    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TError>> InspectAsync<T, TError>(this Task<Result<T, TError>> task, Func<T, ValueTask> action)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).InspectAsync(action);

    // ---------- InspectError ----------

    public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(this ValueTask<Result<T, TError>> task, Action<TError> action)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return new(task.Result.InspectError(action));
        return Await(task, action);
        static async ValueTask<Result<T, TError>> Await(ValueTask<Result<T, TError>> task, Action<TError> action)
            => (await task.ConfigureAwait(false)).InspectError(action);
    }

    public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(this ValueTask<Result<T, TError>> task, Func<TError, Task> action)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result.InspectErrorAsync(action);
        return Await(task, action);
        static async ValueTask<Result<T, TError>> Await(ValueTask<Result<T, TError>> task, Func<TError, Task> action)
            => await (await task.ConfigureAwait(false)).InspectErrorAsync(action).ConfigureAwait(false);
    }

    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(this ValueTask<Result<T, TError>> task, Func<TError, ValueTask> action)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result.InspectErrorAsync(action);
        return Await(task, action);
        static async ValueTask<Result<T, TError>> Await(ValueTask<Result<T, TError>> task, Func<TError, ValueTask> action)
            => await (await task.ConfigureAwait(false)).InspectErrorAsync(action).ConfigureAwait(false);
    }

    public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(this Task<Result<T, TError>> task, Action<TError> action)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).InspectErrorAsync(action);

    public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(this Task<Result<T, TError>> task, Func<TError, Task> action)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).InspectErrorAsync(action);

    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TError>> InspectErrorAsync<T, TError>(this Task<Result<T, TError>> task, Func<TError, ValueTask> action)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).InspectErrorAsync(action);

    // ---------- UnwrapOr / UnwrapOrElse ----------

    public static ValueTask<T> UnwrapOrAsync<T, TError>(this ValueTask<Result<T, TError>> task, T defaultValue)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.UnwrapOr(defaultValue)) : Uninitialized<T>();
        return Await(task, defaultValue);
        static async ValueTask<T> Await(ValueTask<Result<T, TError>> task, T defaultValue)
            => (await task.ConfigureAwait(false)).UnwrapOr(defaultValue);
    }

    public static ValueTask<T> UnwrapOrAsync<T, TError>(this Task<Result<T, TError>> task, T defaultValue)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).UnwrapOrAsync(defaultValue);

    public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this ValueTask<Result<T, TError>> task, Func<TError, T> defaultValue)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.UnwrapOrElse(defaultValue)) : Uninitialized<T>();
        return Await(task, defaultValue);
        static async ValueTask<T> Await(ValueTask<Result<T, TError>> task, Func<TError, T> defaultValue)
            => (await task.ConfigureAwait(false)).UnwrapOrElse(defaultValue);
    }

    public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this ValueTask<Result<T, TError>> task, Func<TError, Task<T>> defaultValue)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.UnwrapOrElseAsync(defaultValue) : Uninitialized<T>();
        return Await(task, defaultValue);
        static async ValueTask<T> Await(ValueTask<Result<T, TError>> task, Func<TError, Task<T>> defaultValue)
            => await (await task.ConfigureAwait(false)).UnwrapOrElseAsync(defaultValue).ConfigureAwait(false);
    }

    [OverloadResolutionPriority(1)]
    public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this ValueTask<Result<T, TError>> task, Func<TError, ValueTask<T>> defaultValue)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.UnwrapOrElseAsync(defaultValue) : Uninitialized<T>();
        return Await(task, defaultValue);
        static async ValueTask<T> Await(ValueTask<Result<T, TError>> task, Func<TError, ValueTask<T>> defaultValue)
            => await (await task.ConfigureAwait(false)).UnwrapOrElseAsync(defaultValue).ConfigureAwait(false);
    }

    public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this Task<Result<T, TError>> task, Func<TError, T> defaultValue)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).UnwrapOrElseAsync(defaultValue);

    public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this Task<Result<T, TError>> task, Func<TError, Task<T>> defaultValue)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).UnwrapOrElseAsync(defaultValue);

    [OverloadResolutionPriority(1)]
    public static ValueTask<T> UnwrapOrElseAsync<T, TError>(this Task<Result<T, TError>> task, Func<TError, ValueTask<T>> defaultValue)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).UnwrapOrElseAsync(defaultValue);

    // ---------- Match ----------

    public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this ValueTask<Result<T, TError>> task, Func<T, TResult> ok, Func<TError, TResult> error)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.Match(ok, error)) : Uninitialized<TResult>();
        return Await(task, ok, error);
        static async ValueTask<TResult> Await(ValueTask<Result<T, TError>> task, Func<T, TResult> ok, Func<TError, TResult> error)
            => (await task.ConfigureAwait(false)).Match(ok, error);
    }

    public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this ValueTask<Result<T, TError>> task, Func<T, Task<TResult>> ok, Func<TError, Task<TResult>> error)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? new(r.Match(ok, error)) : Uninitialized<TResult>();
        return Await(task, ok, error);
        static async ValueTask<TResult> Await(ValueTask<Result<T, TError>> task, Func<T, Task<TResult>> ok, Func<TError, Task<TResult>> error)
            => await (await task.ConfigureAwait(false)).Match(ok, error).ConfigureAwait(false);
    }

    [OverloadResolutionPriority(1)]
    public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this ValueTask<Result<T, TError>> task, Func<T, ValueTask<TResult>> ok, Func<TError, ValueTask<TResult>> error)
        where T : notnull where TError : notnull
    {
        if (task.IsCompletedSuccessfully) return task.Result is { HasValue: true } r ? r.Match(ok, error) : Uninitialized<TResult>();
        return Await(task, ok, error);
        static async ValueTask<TResult> Await(ValueTask<Result<T, TError>> task, Func<T, ValueTask<TResult>> ok, Func<TError, ValueTask<TResult>> error)
            => await (await task.ConfigureAwait(false)).Match(ok, error).ConfigureAwait(false);
    }

    public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this Task<Result<T, TError>> task, Func<T, TResult> ok, Func<TError, TResult> error)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).MatchAsync(ok, error);

    public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this Task<Result<T, TError>> task, Func<T, Task<TResult>> ok, Func<TError, Task<TResult>> error)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).MatchAsync(ok, error);

    [OverloadResolutionPriority(1)]
    public static ValueTask<TResult> MatchAsync<T, TError, TResult>(this Task<Result<T, TError>> task, Func<T, ValueTask<TResult>> ok, Func<TError, ValueTask<TResult>> error)
        where T : notnull where TError : notnull
        => new ValueTask<Result<T, TError>>(task).MatchAsync(ok, error);

    /// <summary>A faulted task for a <c>default</c> result, so the exception surfaces on <c>await</c> as on the slow path.</summary>
    private static ValueTask<TResult> Uninitialized<TResult>() => new(Task.FromException<TResult>(ResultGuard.NotInitialized()));
}
