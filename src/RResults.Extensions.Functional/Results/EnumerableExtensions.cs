using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using RResults.Results;

namespace RResults.Extensions.Functional.Results;

/// <summary>Operations on sequences of results.</summary>
public static class EnumerableExtensions
{
    /// <summary>All values, or the first error. Rust: <c>collect::&lt;Result&lt;Vec&lt;T&gt;, E&gt;&gt;()</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when an element is a <c>default</c> result.</exception>
    public static Result<T[], TError> Sequence<T, TError>(this IEnumerable<Result<T, TError>> results)
        where T : notnull
        where TError : notnull
    {
        if (results is Result<T, TError>[] array) return SequenceSpan(array.AsSpan());
        if (results is List<Result<T, TError>> list) return SequenceSpan(CollectionsMarshal.AsSpan(list));

        if (results.TryGetNonEnumeratedCount(out var count))
        {
            if (count == 0) return Result<T[], TError>.Ok(Array.Empty<T>());
            var values = new T[count];
            var index = 0;
            foreach (var result in results)
            {
                if (result.IsOk) values[index++] = result._value!;
                else if (result.IsError) return Result<T[], TError>.Error(result._error!);
                else throw ResultGuard.NotInitialized();
            }
            return Result<T[], TError>.Ok(values);
        }

        return CollectPooled(results, static result => result);
    }

    /// <summary>Applies <paramref name="selector"/> to each element; returns all values or the first error.</summary>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="selector"/> returns a <c>default</c> result.</exception>
    public static Result<T[], TError> Traverse<TSource, T, TError>(
        this IEnumerable<TSource> source,
        Func<TSource, Result<T, TError>> selector)
        where T : notnull
        where TError : notnull
    {
        if (source is TSource[] array) return TraverseSpan<TSource, T, TError>(array.AsSpan(), selector);
        if (source is List<TSource> list) return TraverseSpan<TSource, T, TError>(CollectionsMarshal.AsSpan(list), selector);

        if (source.TryGetNonEnumeratedCount(out var count))
        {
            if (count == 0) return Result<T[], TError>.Ok(Array.Empty<T>());
            var values = new T[count];
            var index = 0;
            foreach (var item in source)
            {
                var result = selector(item);
                if (result.IsOk) values[index++] = result._value!;
                else if (result.IsError) return Result<T[], TError>.Error(result._error!);
                else throw ResultGuard.NotInitialized();
            }
            return Result<T[], TError>.Ok(values);
        }

        return CollectPooled(source, selector);
    }

    /// <summary>Applies <paramref name="selector"/> to each element; returns all values or the first error.</summary>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="selector"/> returns a <c>default</c> result.</exception>
    public static Result<T[], TError> Traverse<TSource, T, TError>(
        this ReadOnlySpan<TSource> source,
        Func<TSource, Result<T, TError>> selector)
        where T : notnull
        where TError : notnull
        => TraverseSpan<TSource, T, TError>(source, selector);

    /// <summary>All values, or the first error. Rust: <c>collect::&lt;Result&lt;Vec&lt;T&gt;, E&gt;&gt;()</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when an element is a <c>default</c> result.</exception>
    public static Result<T[], TError> Sequence<T, TError>(this ReadOnlySpan<Result<T, TError>> results)
        where T : notnull
        where TError : notnull
        => SequenceSpan(results);

    /// <summary>
    /// Applies <paramref name="selector"/> and writes each value into <paramref name="destination"/> without allocating.
    /// Returns the number written, or the first error. Rust: <c>collect</c> into a preallocated buffer.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when <paramref name="destination"/> is shorter than <paramref name="source"/>.</exception>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="selector"/> returns a <c>default</c> result.</exception>
    public static Result<int, TError> TryTraverse<TSource, T, TError>(
        this ReadOnlySpan<TSource> source,
        Span<T> destination,
        Func<TSource, Result<T, TError>> selector)
        where T : notnull
        where TError : notnull
    {
        if (destination.Length < source.Length)
            throw new ArgumentException("Destination is shorter than source.", nameof(destination));

        for (var i = 0; i < source.Length; i++)
        {
            var result = selector(source[i]);
            if (result.IsOk) destination[i] = result._value!;
            else if (result.IsError) return Result<int, TError>.Error(result._error!);
            else throw ResultGuard.NotInitialized();
        }
        return Result<int, TError>.Ok(source.Length);
    }

    private static Result<T[], TError> SequenceSpan<T, TError>(ReadOnlySpan<Result<T, TError>> results)
        where T : notnull
        where TError : notnull
    {
        // The results already exist, so find the first error before allocating: the error path allocates nothing.
        foreach (ref readonly var result in results)
        {
            if (result.IsOk) continue;
            if (result.IsError) return Result<T[], TError>.Error(result._error!);
            throw ResultGuard.NotInitialized();
        }

        if (results.Length == 0) return Result<T[], TError>.Ok(Array.Empty<T>());
        var values = new T[results.Length];
        for (var i = 0; i < results.Length; i++) values[i] = results[i]._value!;
        return Result<T[], TError>.Ok(values);
    }

    private static Result<T[], TError> TraverseSpan<TSource, T, TError>(
        ReadOnlySpan<TSource> source,
        Func<TSource, Result<T, TError>> selector)
        where T : notnull
        where TError : notnull
    {
        if (source.Length == 0) return Result<T[], TError>.Ok(Array.Empty<T>());
        var values = new T[source.Length];
        for (var i = 0; i < source.Length; i++)
        {
            var result = selector(source[i]);
            if (result.IsOk) values[i] = result._value!;
            else if (result.IsError) return Result<T[], TError>.Error(result._error!);
            else throw ResultGuard.NotInitialized();
        }
        return Result<T[], TError>.Ok(values);
    }

    /// <summary>Collects into a rented buffer, copying to an exact-size array only on success.</summary>
    private static Result<T[], TError> CollectPooled<TSource, T, TError>(
        IEnumerable<TSource> source,
        Func<TSource, Result<T, TError>> selector)
        where T : notnull
        where TError : notnull
    {
        var clear = RuntimeHelpers.IsReferenceOrContainsReferences<T>();
        var buffer = ArrayPool<T>.Shared.Rent(16);
        var count = 0;
        try
        {
            foreach (var item in source)
            {
                var result = selector(item);
                if (result.IsOk)
                {
                    if (count == buffer.Length)
                    {
                        var bigger = ArrayPool<T>.Shared.Rent(buffer.Length * 2);
                        Array.Copy(buffer, bigger, count);
                        ArrayPool<T>.Shared.Return(buffer, clear);
                        buffer = bigger;
                    }
                    buffer[count++] = result._value!;
                }
                else if (result.IsError) return Result<T[], TError>.Error(result._error!);
                else throw ResultGuard.NotInitialized();
            }

            return count == 0
                ? Result<T[], TError>.Ok(Array.Empty<T>())
                : Result<T[], TError>.Ok(buffer.AsSpan(0, count).ToArray());
        }
        finally
        {
            ArrayPool<T>.Shared.Return(buffer, clear);
        }
    }

    /// <summary>Yields the value of each <c>Ok</c> and skips each <c>Err</c>. Rust: <c>flatten</c> over results.</summary>
    /// <exception cref="InvalidOperationException">Thrown when an element is a <c>default</c> result.</exception>
    public static IEnumerable<T> Values<T, TError>(this IEnumerable<Result<T, TError>> results)
        where T : notnull
        where TError : notnull
    {
        foreach (var result in results)
        {
            if (result.IsOk) yield return result._value!;
            else if (!result.IsError) throw ResultGuard.NotInitialized();
        }
    }

    /// <summary>Yields the error of each <c>Err</c> and skips each <c>Ok</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when an element is a <c>default</c> result.</exception>
    public static IEnumerable<TError> Errors<T, TError>(this IEnumerable<Result<T, TError>> results)
        where T : notnull
        where TError : notnull
    {
        foreach (var result in results)
        {
            if (result.IsError) yield return result._error!;
            else if (!result.IsOk) throw ResultGuard.NotInitialized();
        }
    }

    /// <summary>Splits the results into the values of the <c>Ok</c> ones and the errors of the <c>Err</c> ones, keeping their order.</summary>
    /// <exception cref="InvalidOperationException">Thrown when an element is a <c>default</c> result.</exception>
    public static (T[] Values, TError[] Errors) Partition<T, TError>(this IEnumerable<Result<T, TError>> results)
        where T : notnull
        where TError : notnull
    {
        var values = new List<T>();
        var errors = new List<TError>();
        foreach (var result in results)
        {
            if (result.IsOk) values.Add(result._value!);
            else if (result.IsError) errors.Add(result._error!);
            else throw ResultGuard.NotInitialized();
        }

        return (values.ToArray(), errors.ToArray());
    }
}
