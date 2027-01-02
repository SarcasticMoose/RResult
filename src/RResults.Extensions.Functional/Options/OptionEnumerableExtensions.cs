using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using RResults.Options;

namespace RResults.Extensions.Functional.Options;

/// <summary>Operations on sequences of options.</summary>
public static class OptionEnumerableExtensions
{
    /// <summary>All values, or <c>None</c> if any element is <c>None</c>. Rust: <c>collect::&lt;Option&lt;Vec&lt;T&gt;&gt;&gt;()</c>.</summary>
    public static Option<T[]> Sequence<T>(this IEnumerable<Option<T>> options)
    {
        if (options is Option<T>[] array) return SequenceSpan(array.AsSpan());
        if (options is List<Option<T>> list) return SequenceSpan(CollectionsMarshal.AsSpan(list));

        if (options.TryGetNonEnumeratedCount(out var count))
        {
            if (count == 0) return Option<T[]>.Some(Array.Empty<T>());
            var values = new T[count];
            var index = 0;
            foreach (var option in options)
            {
                if (!option._isSome) return Option<T[]>.None;
                values[index++] = option._value;
            }
            return Option<T[]>.Some(values);
        }

        return CollectPooled(options, static option => option);
    }

    /// <summary>All values, or <c>None</c> if any element is <c>None</c>. Rust: <c>collect::&lt;Option&lt;Vec&lt;T&gt;&gt;&gt;()</c>.</summary>
    public static Option<T[]> Sequence<T>(this ReadOnlySpan<Option<T>> options)
        => SequenceSpan(options);

    /// <summary>Applies <paramref name="selector"/> to each element; returns all values, or <c>None</c> at the first <c>None</c>.</summary>
    public static Option<T[]> Traverse<TSource, T>(
        this IEnumerable<TSource> source,
        Func<TSource, Option<T>> selector)
    {
        if (source is TSource[] array) return TraverseSpan(array.AsSpan(), selector);
        if (source is List<TSource> list) return TraverseSpan(CollectionsMarshal.AsSpan(list), selector);

        if (source.TryGetNonEnumeratedCount(out var count))
        {
            if (count == 0) return Option<T[]>.Some(Array.Empty<T>());
            var values = new T[count];
            var index = 0;
            foreach (var item in source)
            {
                var option = selector(item);
                if (!option._isSome) return Option<T[]>.None;
                values[index++] = option._value;
            }
            return Option<T[]>.Some(values);
        }

        return CollectPooled(source, selector);
    }

    /// <summary>Applies <paramref name="selector"/> to each element; returns all values, or <c>None</c> at the first <c>None</c>.</summary>
    public static Option<T[]> Traverse<TSource, T>(
        this ReadOnlySpan<TSource> source,
        Func<TSource, Option<T>> selector)
        => TraverseSpan(source, selector);

    /// <summary>
    /// Applies <paramref name="selector"/> and writes each value into <paramref name="destination"/> without allocating.
    /// Returns the number written, or <c>None</c> at the first <c>None</c>.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when <paramref name="destination"/> is shorter than <paramref name="source"/>.</exception>
    public static Option<int> TryTraverse<TSource, T>(
        this ReadOnlySpan<TSource> source,
        Span<T> destination,
        Func<TSource, Option<T>> selector)
    {
        if (destination.Length < source.Length)
            throw new ArgumentException("Destination is shorter than source.", nameof(destination));

        for (var i = 0; i < source.Length; i++)
        {
            var option = selector(source[i]);
            if (!option._isSome) return Option<int>.None;
            destination[i] = option._value;
        }
        return Option<int>.Some(source.Length);
    }

    /// <summary>Yields the value of each <c>Some</c> and skips each <c>None</c>. Rust: <c>flatten</c> over options.</summary>
    public static IEnumerable<T> Values<T>(this IEnumerable<Option<T>> options)
    {
        foreach (var option in options)
        {
            if (option._isSome) yield return option._value;
        }
    }

    /// <summary>Applies <paramref name="selector"/> lazily and yields only the <c>Some</c> values. Rust: <c>filter_map</c>.</summary>
    public static IEnumerable<T> FilterMap<TSource, T>(
        this IEnumerable<TSource> source,
        Func<TSource, Option<T>> selector)
    {
        foreach (var item in source)
        {
            var option = selector(item);
            if (option._isSome) yield return option._value;
        }
    }

    private static Option<T[]> SequenceSpan<T>(ReadOnlySpan<Option<T>> options)
    {
        // The options already exist, so find the first None before allocating: the None path allocates nothing.
        foreach (ref readonly var option in options)
        {
            if (!option._isSome) return Option<T[]>.None;
        }

        if (options.Length == 0) return Option<T[]>.Some(Array.Empty<T>());
        var values = new T[options.Length];
        for (var i = 0; i < options.Length; i++) values[i] = options[i]._value;
        return Option<T[]>.Some(values);
    }

    private static Option<T[]> TraverseSpan<TSource, T>(
        ReadOnlySpan<TSource> source,
        Func<TSource, Option<T>> selector)
    {
        if (source.Length == 0) return Option<T[]>.Some(Array.Empty<T>());
        var values = new T[source.Length];
        for (var i = 0; i < source.Length; i++)
        {
            var option = selector(source[i]);
            if (!option._isSome) return Option<T[]>.None;
            values[i] = option._value;
        }
        return Option<T[]>.Some(values);
    }

    /// <summary>Collects into a rented buffer, copying to an exact-size array only on success.</summary>
    private static Option<T[]> CollectPooled<TSource, T>(
        IEnumerable<TSource> source,
        Func<TSource, Option<T>> selector)
    {
        var clear = RuntimeHelpers.IsReferenceOrContainsReferences<T>();
        var buffer = ArrayPool<T>.Shared.Rent(16);
        var count = 0;
        try
        {
            foreach (var item in source)
            {
                var option = selector(item);
                if (!option._isSome) return Option<T[]>.None;

                if (count == buffer.Length)
                {
                    var bigger = ArrayPool<T>.Shared.Rent(buffer.Length * 2);
                    Array.Copy(buffer, bigger, count);
                    ArrayPool<T>.Shared.Return(buffer, clear);
                    buffer = bigger;
                }
                buffer[count++] = option._value;
            }

            return count == 0
                ? Option<T[]>.Some(Array.Empty<T>())
                : Option<T[]>.Some(buffer.AsSpan(0, count).ToArray());
        }
        finally
        {
            ArrayPool<T>.Shared.Return(buffer, clear);
        }
    }
}
