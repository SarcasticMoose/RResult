using RResults.Options;

namespace RResults.Extensions.Functional.Options;

/// <summary>Gets the value out of an option, with a fallback for <c>None</c>.</summary>
public static class OptionUnwrapExtensions
{
    /// <summary>The value, or <paramref name="value"/> on <c>None</c>. Rust: <c>Option::unwrap_or</c>.</summary>
    public static T UnwrapOr<T>(this Option<T> opt, T value)
        => opt.IsSome ? opt._value : value;

    /// <summary>The value, or the result of <paramref name="fallback"/> on <c>None</c>. Rust: <c>Option::unwrap_or_else</c>.</summary>
    public static T UnwrapOrElse<T>(this Option<T> opt, Func<T> fallback)
        => opt.IsSome ? opt._value : fallback();

    /// <summary>The value, or <c>default(T)</c> on <c>None</c>. Rust: <c>Option::unwrap_or_default</c>.</summary>
    public static T UnwrapOrDefault<T>(this Option<T> opt)
        => opt.IsSome ? opt._value : default!;
}
