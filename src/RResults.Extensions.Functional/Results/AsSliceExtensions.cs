using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using RResults.Results;

namespace RResults.Extensions.Functional.Results;

/// <summary>Span views of a result's value.</summary>
public static class AsSliceExtensions
{
    /// <summary>A span with the value, or an empty span on error.</summary>
    public static ReadOnlySpan<T> AsSlice<T, TError>(this ref readonly Result<T, TError> result)
        where T : notnull
        where TError : notnull
    {
        return !result.IsOk
            ? ReadOnlySpan<T>.Empty
            : MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef<T>(in result._value!), 1);
    }

    /// <summary>The array as a span, or an empty span on error.</summary>
    public static ReadOnlySpan<T> AsSlice<T, TError>(this ref readonly Result<T[], TError> result)
        where TError : notnull
    {
        return !result.IsOk ? ReadOnlySpan<T>.Empty : result._value!.AsSpan();
    }

    /// <summary>The string as a span, or an empty span on error.</summary>
    public static ReadOnlySpan<char> AsSlice<TError>(this ref readonly Result<string, TError> result)
        where TError : notnull
    {
        return !result.IsOk ? ReadOnlySpan<char>.Empty : result._value!.AsSpan();
    }
}
