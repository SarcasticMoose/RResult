using RResults.Options;

namespace RResults.Extensions.Functional.Options;

/// <summary>Tests the value of an option.</summary>
public static class OptionPredicateExtensions
{
    /// <summary><c>Some</c> and the value matches. Rust: <c>Option::is_some_and</c>.</summary>
    public static bool IsSomeAnd<T>(this Option<T> opt, Func<T, bool> predicate)
        => opt.IsSome && predicate(opt._value);

    /// <summary><c>None</c>, or the value matches. Rust: <c>Option::is_none_or</c>.</summary>
    public static bool IsNoneOr<T>(this Option<T> opt, Func<T, bool> predicate)
        => opt.IsNone || predicate(opt._value);
}
