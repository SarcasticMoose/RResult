using System.Runtime.CompilerServices;
using RResults.Options;

namespace RResults.Extensions.Functional.Options.Async;

/// <summary>LINQ query syntax for async options; sources and steps may be <c>Task</c>, <c>ValueTask</c> or sync.</summary>
public static class OptionAsyncLinqExtensions
{
    /// <summary>Async source, sync projection.</summary>
    public static ValueTask<Option<TNew>> Select<T, TNew>(this ValueTask<Option<T>> task, Func<T, TNew> selector)
        => task.MapAsync(selector);

    /// <summary>Async source, sync projection.</summary>
    public static ValueTask<Option<TNew>> Select<T, TNew>(this Task<Option<T>> task, Func<T, TNew> selector)
        => task.MapAsync(selector);

    /// <summary>Sync source, async next step.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<TNew>> SelectMany<T, TNext, TNew>(
        this Option<T> option, Func<T, ValueTask<Option<TNext>>> next, Func<T, TNext, TNew> projector)
    {
        if (!option._isSome) return Option<TNew>.None;

        var value = option._value;
        var inner = await next(value).ConfigureAwait(false);
        return inner._isSome ? Option<TNew>.Some(projector(value, inner._value)) : Option<TNew>.None;
    }

    /// <summary>Sync source, async next step.</summary>
    public static async ValueTask<Option<TNew>> SelectMany<T, TNext, TNew>(
        this Option<T> option, Func<T, Task<Option<TNext>>> next, Func<T, TNext, TNew> projector)
    {
        if (!option._isSome) return Option<TNew>.None;

        var value = option._value;
        var inner = await next(value).ConfigureAwait(false);
        return inner._isSome ? Option<TNew>.Some(projector(value, inner._value)) : Option<TNew>.None;
    }

    /// <summary>Async source, sync next step.</summary>
    public static async ValueTask<Option<TNew>> SelectMany<T, TNext, TNew>(
        this ValueTask<Option<T>> task, Func<T, Option<TNext>> next, Func<T, TNext, TNew> projector)
        => (await task.ConfigureAwait(false)).SelectMany(next, projector);

    /// <summary>Async source, async next step.</summary>
    public static async ValueTask<Option<TNew>> SelectMany<T, TNext, TNew>(
        this ValueTask<Option<T>> task, Func<T, Task<Option<TNext>>> next, Func<T, TNext, TNew> projector)
        => await (await task.ConfigureAwait(false)).SelectMany(next, projector).ConfigureAwait(false);

    /// <summary>Async source, async next step.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<TNew>> SelectMany<T, TNext, TNew>(
        this ValueTask<Option<T>> task, Func<T, ValueTask<Option<TNext>>> next, Func<T, TNext, TNew> projector)
        => await (await task.ConfigureAwait(false)).SelectMany(next, projector).ConfigureAwait(false);

    /// <summary>Task source, sync next step.</summary>
    public static async ValueTask<Option<TNew>> SelectMany<T, TNext, TNew>(
        this Task<Option<T>> task, Func<T, Option<TNext>> next, Func<T, TNext, TNew> projector)
        => (await task.ConfigureAwait(false)).SelectMany(next, projector);

    /// <summary>Task source, async next step.</summary>
    public static async ValueTask<Option<TNew>> SelectMany<T, TNext, TNew>(
        this Task<Option<T>> task, Func<T, Task<Option<TNext>>> next, Func<T, TNext, TNew> projector)
        => await (await task.ConfigureAwait(false)).SelectMany(next, projector).ConfigureAwait(false);

    /// <summary>Task source, async next step.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<TNew>> SelectMany<T, TNext, TNew>(
        this Task<Option<T>> task, Func<T, ValueTask<Option<TNext>>> next, Func<T, TNext, TNew> projector)
        => await (await task.ConfigureAwait(false)).SelectMany(next, projector).ConfigureAwait(false);
}
