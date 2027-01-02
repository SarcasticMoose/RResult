using System.Runtime.CompilerServices;
using RResults.Options;

namespace RResults.Extensions.Functional.Options.Async;

/// <summary>Async collection helpers for options.</summary>
public static class OptionCollectionAsync
{
    /// <summary>Applies an async selector one element at a time; returns all values, or <c>None</c> at the first <c>None</c>.</summary>
    public static ValueTask<Option<T[]>> TraverseAsync<TSource, T>(
        this IEnumerable<TSource> source,
        Func<TSource, Task<Option<T>>> selector)
        => source.TraverseAsync(item => new ValueTask<Option<T>>(selector(item)));

    /// <summary>Applies an async selector one element at a time; returns all values, or <c>None</c> at the first <c>None</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static async ValueTask<Option<T[]>> TraverseAsync<TSource, T>(
        this IEnumerable<TSource> source,
        Func<TSource, ValueTask<Option<T>>> selector)
    {
        var collector = new Collector<T>(source.TryGetNonEnumeratedCount(out var count) ? count : -1);
        foreach (var item in source)
        {
            var option = await selector(item).ConfigureAwait(false);
            if (!option._isSome) return Option<T[]>.None;
            collector.Add(option._value);
        }

        return Option<T[]>.Some(collector.ToArray());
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
            else _list = [];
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

        public readonly T[] ToArray()
        {
            if (_list is not null) return [.. _list];
            return _count == _array!.Length ? _array : _array[.._count];
        }
    }
}
