using RResults.Options;

namespace RResults.Extensions.Functional.Options;

/// <summary>Converts an option to an enumerable of zero or one values.</summary>
public static class OptionConversionExtensions
{
    /// <summary>The value as a sequence of zero or one. Rust: <c>Option::iter</c>.</summary>
    public static OptionEnumerable<T> AsEnumerable<T>(this Option<T> opt)
        => new(opt.IsSome, opt._value);
}
