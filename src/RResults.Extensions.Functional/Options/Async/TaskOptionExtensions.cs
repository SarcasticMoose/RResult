using System.Runtime.CompilerServices;
using RResults.Options;

namespace RResults.Extensions.Functional.Options.Async;

/// <summary>
/// Option operations on <c>ValueTask&lt;Option&lt;T&gt;&gt;</c> and <c>Task&lt;Option&lt;T&gt;&gt;</c>,
/// chainable without awaiting each step.
/// </summary>
/// <remarks>The <c>ValueTask</c> callback overloads have priority, so <c>async</c> lambdas bind to them.</remarks>
public static class TaskOptionExtensions
{
    /// <summary>Awaits the option, then <c>Map</c>.</summary>
    public static async ValueTask<Option<TNew>> MapAsync<T, TNew>(this ValueTask<Option<T>> task, Func<T, TNew> map)
        => (await task.ConfigureAwait(false)).Map(map);

    /// <summary>Awaits the option, then <c>MapAsync</c>.</summary>
    public static async ValueTask<Option<TNew>> MapAsync<T, TNew>(this ValueTask<Option<T>> task, Func<T, Task<TNew>> map)
        => await (await task.ConfigureAwait(false)).MapAsync(map).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>MapAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<TNew>> MapAsync<T, TNew>(this ValueTask<Option<T>> task, Func<T, ValueTask<TNew>> map)
        => await (await task.ConfigureAwait(false)).MapAsync(map).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>AndThen</c>.</summary>
    public static async ValueTask<Option<TNew>> AndThenAsync<T, TNew>(this ValueTask<Option<T>> task, Func<T, Option<TNew>> next)
        => (await task.ConfigureAwait(false)).AndThen(next);

    /// <summary>Awaits the option, then <c>AndThenAsync</c>.</summary>
    public static async ValueTask<Option<TNew>> AndThenAsync<T, TNew>(this ValueTask<Option<T>> task, Func<T, Task<Option<TNew>>> next)
        => await (await task.ConfigureAwait(false)).AndThenAsync(next).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>AndThenAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<TNew>> AndThenAsync<T, TNew>(this ValueTask<Option<T>> task, Func<T, ValueTask<Option<TNew>>> next)
        => await (await task.ConfigureAwait(false)).AndThenAsync(next).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>OrElse</c>.</summary>
    public static async ValueTask<Option<T>> OrElseAsync<T>(this ValueTask<Option<T>> task, Func<Option<T>> orElse)
        => (await task.ConfigureAwait(false)).OrElse(orElse);

    /// <summary>Awaits the option, then <c>OrElseAsync</c>.</summary>
    public static async ValueTask<Option<T>> OrElseAsync<T>(this ValueTask<Option<T>> task, Func<Task<Option<T>>> orElse)
        => await (await task.ConfigureAwait(false)).OrElseAsync(orElse).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>OrElseAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<T>> OrElseAsync<T>(this ValueTask<Option<T>> task, Func<ValueTask<Option<T>>> orElse)
        => await (await task.ConfigureAwait(false)).OrElseAsync(orElse).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>Filter</c>.</summary>
    public static async ValueTask<Option<T>> FilterAsync<T>(this ValueTask<Option<T>> task, Func<T, bool> predicate)
        => (await task.ConfigureAwait(false)).Filter(predicate);

    /// <summary>Awaits the option, then <c>FilterAsync</c>.</summary>
    public static async ValueTask<Option<T>> FilterAsync<T>(this ValueTask<Option<T>> task, Func<T, Task<bool>> predicate)
        => await (await task.ConfigureAwait(false)).FilterAsync(predicate).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>FilterAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<T>> FilterAsync<T>(this ValueTask<Option<T>> task, Func<T, ValueTask<bool>> predicate)
        => await (await task.ConfigureAwait(false)).FilterAsync(predicate).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>Inspect</c>.</summary>
    public static async ValueTask<Option<T>> InspectAsync<T>(this ValueTask<Option<T>> task, Action<T> action)
        => (await task.ConfigureAwait(false)).Inspect(action);

    /// <summary>Awaits the option, then <c>InspectAsync</c>.</summary>
    public static async ValueTask<Option<T>> InspectAsync<T>(this ValueTask<Option<T>> task, Func<T, Task> action)
        => await (await task.ConfigureAwait(false)).InspectAsync(action).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>InspectAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<T>> InspectAsync<T>(this ValueTask<Option<T>> task, Func<T, ValueTask> action)
        => await (await task.ConfigureAwait(false)).InspectAsync(action).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>UnwrapOr</c>.</summary>
    public static async ValueTask<T> UnwrapOrAsync<T>(this ValueTask<Option<T>> task, T defaultValue)
        => (await task.ConfigureAwait(false)).UnwrapOr(defaultValue);

    /// <summary>Awaits the option, then <c>UnwrapOrElse</c>.</summary>
    public static async ValueTask<T> UnwrapOrElseAsync<T>(this ValueTask<Option<T>> task, Func<T> defaultValue)
        => (await task.ConfigureAwait(false)).UnwrapOrElse(defaultValue);

    /// <summary>Awaits the option, then <c>UnwrapOrElseAsync</c>.</summary>
    public static async ValueTask<T> UnwrapOrElseAsync<T>(this ValueTask<Option<T>> task, Func<Task<T>> defaultValue)
        => await (await task.ConfigureAwait(false)).UnwrapOrElseAsync(defaultValue).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>UnwrapOrElseAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<T> UnwrapOrElseAsync<T>(this ValueTask<Option<T>> task, Func<ValueTask<T>> defaultValue)
        => await (await task.ConfigureAwait(false)).UnwrapOrElseAsync(defaultValue).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>Match</c>.</summary>
    public static async ValueTask<TResult> MatchAsync<T, TResult>(this ValueTask<Option<T>> task, Func<T, TResult> some, Func<TResult> none)
        => (await task.ConfigureAwait(false)).Match(some, none);

    /// <summary>Awaits the option, then <c>MatchAsync</c>.</summary>
    public static async ValueTask<TResult> MatchAsync<T, TResult>(this ValueTask<Option<T>> task, Func<T, Task<TResult>> some, Func<Task<TResult>> none)
        => await (await task.ConfigureAwait(false)).MatchAsync(some, none).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>MatchAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<TResult> MatchAsync<T, TResult>(this ValueTask<Option<T>> task, Func<T, ValueTask<TResult>> some, Func<ValueTask<TResult>> none)
        => await (await task.ConfigureAwait(false)).MatchAsync(some, none).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>Map</c>.</summary>
    public static async ValueTask<Option<TNew>> MapAsync<T, TNew>(this Task<Option<T>> task, Func<T, TNew> map)
        => (await task.ConfigureAwait(false)).Map(map);

    /// <summary>Awaits the option, then <c>MapAsync</c>.</summary>
    public static async ValueTask<Option<TNew>> MapAsync<T, TNew>(this Task<Option<T>> task, Func<T, Task<TNew>> map)
        => await (await task.ConfigureAwait(false)).MapAsync(map).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>MapAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<TNew>> MapAsync<T, TNew>(this Task<Option<T>> task, Func<T, ValueTask<TNew>> map)
        => await (await task.ConfigureAwait(false)).MapAsync(map).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>AndThen</c>.</summary>
    public static async ValueTask<Option<TNew>> AndThenAsync<T, TNew>(this Task<Option<T>> task, Func<T, Option<TNew>> next)
        => (await task.ConfigureAwait(false)).AndThen(next);

    /// <summary>Awaits the option, then <c>AndThenAsync</c>.</summary>
    public static async ValueTask<Option<TNew>> AndThenAsync<T, TNew>(this Task<Option<T>> task, Func<T, Task<Option<TNew>>> next)
        => await (await task.ConfigureAwait(false)).AndThenAsync(next).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>AndThenAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<TNew>> AndThenAsync<T, TNew>(this Task<Option<T>> task, Func<T, ValueTask<Option<TNew>>> next)
        => await (await task.ConfigureAwait(false)).AndThenAsync(next).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>OrElse</c>.</summary>
    public static async ValueTask<Option<T>> OrElseAsync<T>(this Task<Option<T>> task, Func<Option<T>> orElse)
        => (await task.ConfigureAwait(false)).OrElse(orElse);

    /// <summary>Awaits the option, then <c>OrElseAsync</c>.</summary>
    public static async ValueTask<Option<T>> OrElseAsync<T>(this Task<Option<T>> task, Func<Task<Option<T>>> orElse)
        => await (await task.ConfigureAwait(false)).OrElseAsync(orElse).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>OrElseAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<T>> OrElseAsync<T>(this Task<Option<T>> task, Func<ValueTask<Option<T>>> orElse)
        => await (await task.ConfigureAwait(false)).OrElseAsync(orElse).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>Filter</c>.</summary>
    public static async ValueTask<Option<T>> FilterAsync<T>(this Task<Option<T>> task, Func<T, bool> predicate)
        => (await task.ConfigureAwait(false)).Filter(predicate);

    /// <summary>Awaits the option, then <c>FilterAsync</c>.</summary>
    public static async ValueTask<Option<T>> FilterAsync<T>(this Task<Option<T>> task, Func<T, Task<bool>> predicate)
        => await (await task.ConfigureAwait(false)).FilterAsync(predicate).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>FilterAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<T>> FilterAsync<T>(this Task<Option<T>> task, Func<T, ValueTask<bool>> predicate)
        => await (await task.ConfigureAwait(false)).FilterAsync(predicate).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>Inspect</c>.</summary>
    public static async ValueTask<Option<T>> InspectAsync<T>(this Task<Option<T>> task, Action<T> action)
        => (await task.ConfigureAwait(false)).Inspect(action);

    /// <summary>Awaits the option, then <c>InspectAsync</c>.</summary>
    public static async ValueTask<Option<T>> InspectAsync<T>(this Task<Option<T>> task, Func<T, Task> action)
        => await (await task.ConfigureAwait(false)).InspectAsync(action).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>InspectAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<T>> InspectAsync<T>(this Task<Option<T>> task, Func<T, ValueTask> action)
        => await (await task.ConfigureAwait(false)).InspectAsync(action).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>UnwrapOr</c>.</summary>
    public static async ValueTask<T> UnwrapOrAsync<T>(this Task<Option<T>> task, T defaultValue)
        => (await task.ConfigureAwait(false)).UnwrapOr(defaultValue);

    /// <summary>Awaits the option, then <c>UnwrapOrElse</c>.</summary>
    public static async ValueTask<T> UnwrapOrElseAsync<T>(this Task<Option<T>> task, Func<T> defaultValue)
        => (await task.ConfigureAwait(false)).UnwrapOrElse(defaultValue);

    /// <summary>Awaits the option, then <c>UnwrapOrElseAsync</c>.</summary>
    public static async ValueTask<T> UnwrapOrElseAsync<T>(this Task<Option<T>> task, Func<Task<T>> defaultValue)
        => await (await task.ConfigureAwait(false)).UnwrapOrElseAsync(defaultValue).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>UnwrapOrElseAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<T> UnwrapOrElseAsync<T>(this Task<Option<T>> task, Func<ValueTask<T>> defaultValue)
        => await (await task.ConfigureAwait(false)).UnwrapOrElseAsync(defaultValue).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>Match</c>.</summary>
    public static async ValueTask<TResult> MatchAsync<T, TResult>(this Task<Option<T>> task, Func<T, TResult> some, Func<TResult> none)
        => (await task.ConfigureAwait(false)).Match(some, none);

    /// <summary>Awaits the option, then <c>MatchAsync</c>.</summary>
    public static async ValueTask<TResult> MatchAsync<T, TResult>(this Task<Option<T>> task, Func<T, Task<TResult>> some, Func<Task<TResult>> none)
        => await (await task.ConfigureAwait(false)).MatchAsync(some, none).ConfigureAwait(false);

    /// <summary>Awaits the option, then <c>MatchAsync</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<TResult> MatchAsync<T, TResult>(this Task<Option<T>> task, Func<T, ValueTask<TResult>> some, Func<ValueTask<TResult>> none)
        => await (await task.ConfigureAwait(false)).MatchAsync(some, none).ConfigureAwait(false);
}
