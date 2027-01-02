using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using RResults.Options;

namespace RResults.Extensions.Functional.Options;

/// <summary>Span views of an option's value.</summary>
public static class AsSliceExtensions
{
    /// <summary>A span with the value, or an empty span on <c>None</c>.</summary>
    public static ReadOnlySpan<T> AsSlice<T>(this ref Option<T> opt)
    {
        return !opt.IsSome
            ? ReadOnlySpan<T>.Empty
            : MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in opt._value), 1);
    }

    /// <summary>The array as a span, or an empty span on <c>None</c>.</summary>
    public static ReadOnlySpan<T> AsSlice<T>(this ref Option<T[]> opt)
    {
        return !opt.IsSome ? ReadOnlySpan<T>.Empty : opt._value.AsSpan();
    }

    /// <summary>The string as a span, or an empty span on <c>None</c>.</summary>
    public static ReadOnlySpan<char> AsSlice(this ref Option<string> opt)
    {
        return !opt.IsSome ? ReadOnlySpan<char>.Empty : opt._value.AsSpan();
    }
}
