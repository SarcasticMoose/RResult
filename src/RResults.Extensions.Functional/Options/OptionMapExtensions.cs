using RResults.Options;

namespace RResults.Extensions.Functional.Options;

/// <summary>Transforms the value of an option.</summary>
public static class OptionMapExtensions
{
    /// <summary>Maps the value if <c>Some</c>. Rust: <c>Option::map</c>.</summary>
    public static Option<TNew> Map<T, TNew>(this Option<T> opt, Func<T, TNew> map)
        => opt.IsSome ? Option<TNew>.Some(map(opt._value)) : Option<TNew>.None;

    /// <summary>Maps the value, or returns <paramref name="defaultValue"/> on <c>None</c>. Rust: <c>Option::map_or</c>.</summary>
    public static TNew MapOr<T, TNew>(this Option<T> opt, TNew defaultValue, Func<T, TNew> map)
        => opt.IsSome ? map(opt._value) : defaultValue;

    /// <summary>Maps the value, or computes a default on <c>None</c>. Rust: <c>Option::map_or_else</c>.</summary>
    public static TNew MapOrElse<T, TNew>(this Option<T> opt, Func<TNew> defaultFn, Func<T, TNew> map)
        => opt.IsSome ? map(opt._value) : defaultFn();
}
