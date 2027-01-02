using RResults.Options;

namespace RResults.Extensions.Functional.Options;

/// <summary>C# nullable reference conversions. Not in Rust.</summary>
public static class OptionNullableReferenceExtensions
{
    /// <summary><c>null</c> to <c>None</c>, a value to <c>Some</c>.</summary>
    public static Option<T> ToOption<T>(this T? value)
        where T : class
        => value is null ? Option<T>.None : Option<T>.Some(value);

    /// <summary><c>None</c> to <c>null</c>, <c>Some</c> to the value.</summary>
    public static T? ToNullable<T>(this Option<T> opt)
        where T : class
        => opt.IsSome ? opt._value : null;
}
