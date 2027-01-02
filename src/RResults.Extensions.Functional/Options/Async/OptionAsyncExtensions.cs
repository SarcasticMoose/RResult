using System.Runtime.CompilerServices;
using RResults.Options;

namespace RResults.Extensions.Functional.Options.Async;

/// <summary>Option operations with async callbacks.</summary>
/// <remarks>The <c>ValueTask</c> overloads have priority, so <c>async</c> lambdas bind to them.</remarks>
public static class OptionAsyncExtensions
{
    /// <summary>Async <c>Map</c>: maps the value of a <c>Some</c>, leaving <c>None</c> untouched.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<TNew>> MapAsync<T, TNew>(this Option<T> option, Func<T, ValueTask<TNew>> map)
        => option._isSome ? Option<TNew>.Some(await map(option._value).ConfigureAwait(false)) : Option<TNew>.None;

    /// <summary>Async <c>Map</c> with a <see cref="Task{TResult}"/> callback.</summary>
    public static async ValueTask<Option<TNew>> MapAsync<T, TNew>(this Option<T> option, Func<T, Task<TNew>> map)
        => option._isSome ? Option<TNew>.Some(await map(option._value).ConfigureAwait(false)) : Option<TNew>.None;

    /// <summary>Async <c>AndThen</c>: chains an async operation that may return <c>None</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<TNew>> AndThenAsync<T, TNew>(this Option<T> option, Func<T, ValueTask<Option<TNew>>> next)
        => option._isSome ? await next(option._value).ConfigureAwait(false) : Option<TNew>.None;

    /// <summary>Async <c>AndThen</c> with a <see cref="Task{TResult}"/> callback.</summary>
    public static async ValueTask<Option<TNew>> AndThenAsync<T, TNew>(this Option<T> option, Func<T, Task<Option<TNew>>> next)
        => option._isSome ? await next(option._value).ConfigureAwait(false) : Option<TNew>.None;

    /// <summary>Async <c>OrElse</c>: computes an alternative option when <c>None</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<T>> OrElseAsync<T>(this Option<T> option, Func<ValueTask<Option<T>>> orElse)
        => option._isSome ? option : await orElse().ConfigureAwait(false);

    /// <summary>Async <c>OrElse</c> with a <see cref="Task{TResult}"/> callback.</summary>
    public static async ValueTask<Option<T>> OrElseAsync<T>(this Option<T> option, Func<Task<Option<T>>> orElse)
        => option._isSome ? option : await orElse().ConfigureAwait(false);

    /// <summary>Async <c>Filter</c>: keeps the value while the async predicate holds.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<T>> FilterAsync<T>(this Option<T> option, Func<T, ValueTask<bool>> predicate)
        => option._isSome && await predicate(option._value).ConfigureAwait(false) ? option : Option<T>.None;

    /// <summary>Async <c>Filter</c> with a <see cref="Task{TResult}"/> predicate.</summary>
    public static async ValueTask<Option<T>> FilterAsync<T>(this Option<T> option, Func<T, Task<bool>> predicate)
        => option._isSome && await predicate(option._value).ConfigureAwait(false) ? option : Option<T>.None;

    /// <summary>Async <c>Inspect</c>: runs <paramref name="action"/> on the value of a <c>Some</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<T>> InspectAsync<T>(this Option<T> option, Func<T, ValueTask> action)
    {
        if (option._isSome) await action(option._value).ConfigureAwait(false);
        return option;
    }

    /// <summary>Async <c>Inspect</c> with a <see cref="Task"/> callback.</summary>
    public static async ValueTask<Option<T>> InspectAsync<T>(this Option<T> option, Func<T, Task> action)
    {
        if (option._isSome) await action(option._value).ConfigureAwait(false);
        return option;
    }

    /// <summary>Async <c>UnwrapOrElse</c>: returns the value, or computes one for <c>None</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<T> UnwrapOrElseAsync<T>(this Option<T> option, Func<ValueTask<T>> defaultValue)
        => option._isSome ? option._value : await defaultValue().ConfigureAwait(false);

    /// <summary>Async <c>UnwrapOrElse</c> with a <see cref="Task{TResult}"/> callback.</summary>
    public static async ValueTask<T> UnwrapOrElseAsync<T>(this Option<T> option, Func<Task<T>> defaultValue)
        => option._isSome ? option._value : await defaultValue().ConfigureAwait(false);

    /// <summary>Async <c>Match</c>: returns the callback's result for the current case.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<TResult> MatchAsync<T, TResult>(this Option<T> option, Func<T, ValueTask<TResult>> some, Func<ValueTask<TResult>> none)
        => option._isSome
            ? await some(option._value).ConfigureAwait(false)
            : await none().ConfigureAwait(false);

    /// <summary>Async <c>Match</c> with <see cref="Task{TResult}"/> callbacks.</summary>
    public static async ValueTask<TResult> MatchAsync<T, TResult>(this Option<T> option, Func<T, Task<TResult>> some, Func<Task<TResult>> none)
        => option._isSome
            ? await some(option._value).ConfigureAwait(false)
            : await none().ConfigureAwait(false);
}
