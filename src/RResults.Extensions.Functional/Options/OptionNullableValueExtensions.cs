using RResults.Options;

namespace RResults.Extensions.Functional.Options;

/// <summary>C# <c>Nullable&lt;T&gt;</c> conversions for value types. Not in Rust.</summary>
public static class OptionNullableValueExtensions
{
    /// <summary><c>null</c> to <c>None</c>, a value to <c>Some</c>.</summary>
    public static Option<T> ToOption<T>(this T? value)
        where T : struct
        => value.HasValue ? Option<T>.Some(value.GetValueOrDefault()) : Option<T>.None;

    /// <summary><c>None</c> to <c>null</c>, <c>Some</c> to the value.</summary>
    public static T? ToNullable<T>(this Option<T> opt)
        where T : struct
        => opt.IsSome ? opt._value : null;
}
