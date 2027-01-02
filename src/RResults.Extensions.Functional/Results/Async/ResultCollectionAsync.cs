using System.Runtime.CompilerServices;
using RResults.Results;

namespace RResults.Extensions.Functional.Results;

/// <summary>Async helpers for creating results.</summary>
public static class AsyncResult
{
    /// <summary>Awaits <paramref name="func"/> and turns an exception into an error; cancellation is rethrown.</summary>
    public static ValueTask<Result<T, TError>> TryAsync<T, TError>(
        Func<Task<T>> func,
        Func<Exception, TError> mapException)
        where T : notnull
        where TError : notnull
    {
        Task<T> task;
        try
        {
            task = func();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return new ValueTask<Result<T, TError>>(Result<T, TError>.Error(mapException(exception)));
        }

        return task.IsCompletedSuccessfully
            ? new ValueTask<Result<T, TError>>(Result<T, TError>.Ok(task.Result))
            : TryCore(task, mapException);

        static async ValueTask<Result<T, TError>> TryCore(Task<T> task, Func<Exception, TError> mapException)
        {
            try
            {
                return Result<T, TError>.Ok(await task.ConfigureAwait(false));
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                return Result<T, TError>.Error(mapException(exception));
            }
        }
    }

    /// <summary>Awaits <paramref name="func"/> (a <see cref="ValueTask{TResult}"/>) and turns an exception into an error; cancellation is rethrown.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TError>> TryAsync<T, TError>(
        Func<ValueTask<T>> func,
        Func<Exception, TError> mapException)
        where T : notnull
        where TError : notnull
    {
        ValueTask<T> task;
        try
        {
            task = func();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return new ValueTask<Result<T, TError>>(Result<T, TError>.Error(mapException(exception)));
        }

        return task.IsCompletedSuccessfully
            ? new ValueTask<Result<T, TError>>(Result<T, TError>.Ok(task.Result))
            : TryCore(task, mapException);

        static async ValueTask<Result<T, TError>> TryCore(ValueTask<T> task, Func<Exception, TError> mapException)
        {
            try
            {
                return Result<T, TError>.Ok(await task.ConfigureAwait(false));
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                return Result<T, TError>.Error(mapException(exception));
            }
        }
    }

    /// <summary>Applies an async selector one element at a time; returns all values or the first error.</summary>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="selector"/> returns a <c>default</c> result.</exception>
    public static ValueTask<Result<T[], TError>> TraverseAsync<TSource, T, TError>(
        this IEnumerable<TSource> source,
        Func<TSource, Task<Result<T, TError>>> selector)
        where T : notnull
        where TError : notnull
        => source.TraverseAsync(item => new ValueTask<Result<T, TError>>(selector(item)));

    /// <summary>Applies an async selector one element at a time; returns all values or the first error.</summary>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="selector"/> returns a <c>default</c> result.</exception>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T[], TError>> TraverseAsync<TSource, T, TError>(
        this IEnumerable<TSource> source,
        Func<TSource, ValueTask<Result<T, TError>>> selector)
        where T : notnull
        where TError : notnull
    {
        var collector = new Collector<T>(source.TryGetNonEnumeratedCount(out var count) ? count : -1);
        var enumerator = source.GetEnumerator();
        var ownsEnumerator = true;
        try
        {
            while (enumerator.MoveNext())
            {
                var pending = selector(enumerator.Current);
                if (!pending.IsCompletedSuccessfully)
                {
                    // The async continuation disposes the enumerator from here on.
                    ownsEnumerator = false;
                    return TraverseCore(enumerator, collector, pending, selector);
                }

                if (!TryCollect(pending.Result, ref collector, out var failure))
                    return new ValueTask<Result<T[], TError>>(failure);
            }

            return new ValueTask<Result<T[], TError>>(Result<T[], TError>.Ok(collector.ToArray()));
        }
        finally
        {
            if (ownsEnumerator) enumerator.Dispose();
        }
    }

    private static async ValueTask<Result<T[], TError>> TraverseCore<TSource, T, TError>(
        IEnumerator<TSource> enumerator,
        Collector<T> collector,
        ValueTask<Result<T, TError>> pending,
        Func<TSource, ValueTask<Result<T, TError>>> selector)
        where T : notnull
        where TError : notnull
    {
        try
        {
            var result = await pending.ConfigureAwait(false);
            if (!TryCollect(result, ref collector, out var failure)) return failure;

            while (enumerator.MoveNext())
            {
                result = await selector(enumerator.Current).ConfigureAwait(false);
                if (!TryCollect(result, ref collector, out failure)) return failure;
            }

            return Result<T[], TError>.Ok(collector.ToArray());
        }
        finally
        {
            enumerator.Dispose();
        }
    }

    /// <summary>Adds an Ok value to the collector; returns <c>false</c> with the error for an Err (or throws for <c>default</c>).</summary>
    private static bool TryCollect<T, TError>(Result<T, TError> result, ref Collector<T> collector, out Result<T[], TError> failure)
        where T : notnull
        where TError : notnull
    {
        if (result.IsOk)
        {
            collector.Add(result._value!);
            failure = default;
            return true;
        }
        if (result.IsError)
        {
            failure = Result<T[], TError>.Error(result._error!);
            return false;
        }
        throw ResultGuard.NotInitialized();
    }

    /// <summary>Gathers values into an exact-size array when the source count is known, otherwise into a list.</summary>
    private struct Collector<T>
    {
        private T[]? _array;
        private List<T>? _list;
        private int _count;

        public Collector(int expectedCount)
        {
            if (expectedCount >= 0) _array = expectedCount == 0 ? [] : new T[expectedCount];
            else _list = new List<T>();
        }

        public void Add(T value)
        {
            if (_list is null && _count < _array!.Length)
            {
                _array[_count++] = value;
                return;
            }

            if (_list is null)
            {
                _list = new List<T>(_array!);
                _array = null;
            }
            _list.Add(value);
        }

        public T[] ToArray()
        {
            if (_list is not null) return _list.ToArray();
            return _count == _array!.Length ? _array : _array[.._count];
        }
    }
}
