using RResults.Options;

namespace RResults.Extensions.Functional.Options;

/// <summary>Combinators that chain, filter or replace options. Rust: <c>and_then</c>, <c>and</c>, <c>or</c>, <c>or_else</c>, <c>xor</c>, <c>filter</c>, <c>flatten</c>.</summary>
public static class OptionChainExtensions
{
    /// <summary><paramref name="other"/> if <c>Some</c>, else <c>None</c>. Rust: <c>Option::and</c>.</summary>
    public static Option<TOther> And<T, TOther>(this Option<T> opt, Option<TOther> other)
        => opt.IsSome ? other : Option<TOther>.None;

    /// <summary>Chains an operation that returns an option. Rust: <c>Option::and_then</c>.</summary>
    public static Option<TNew> AndThen<T, TNew>(this Option<T> opt, Func<T, Option<TNew>> next)
        => opt.IsSome ? next(opt._value) : Option<TNew>.None;

    /// <summary>The option if <c>Some</c>, else <paramref name="other"/>. Rust: <c>Option::or</c>.</summary>
    public static Option<T> Or<T>(this Option<T> opt, Option<T> other)
        => opt.IsSome ? opt : other;

    /// <summary>The option if <c>Some</c>, else the result of <paramref name="alternative"/>. Rust: <c>Option::or_else</c>.</summary>
    public static Option<T> OrElse<T>(this Option<T> opt, Func<Option<T>> alternative)
        => opt.IsSome ? opt : alternative();

    /// <summary><c>Some</c> only when exactly one of the two is <c>Some</c>. Rust: <c>Option::xor</c>.</summary>
    public static Option<T> Xor<T>(this Option<T> opt, Option<T> other)
    {
        if (opt.IsSome && other.IsNone) return opt;
        if (opt.IsNone && other.IsSome) return other;
        return Option<T>.None;
    }

    /// <summary>Keeps the value only when <paramref name="predicate"/> holds. Rust: <c>Option::filter</c>.</summary>
    public static Option<T> Filter<T>(this Option<T> opt, Func<T, bool> predicate)
        => opt.IsSome && predicate(opt._value) ? opt : Option<T>.None;

    /// <summary>Removes one level of nesting. Rust: <c>Option::flatten</c>.</summary>
    public static Option<T> Flatten<T>(this Option<Option<T>> opt)
        => opt.IsSome ? opt._value : Option<T>.None;
}
