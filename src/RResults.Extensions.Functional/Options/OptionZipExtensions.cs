using RResults.Options;

namespace RResults.Extensions.Functional.Options;

/// <summary>Combines two options into one.</summary>
public static class OptionZipExtensions
{
    /// <summary><c>Some((a, b))</c> when both are <c>Some</c>. Rust: <c>Option::zip</c>.</summary>
    public static Option<(T, TOther)> Zip<T, TOther>(this Option<T> opt, Option<TOther> other)
    {
        if (opt.IsSome && other.IsSome) return Option<(T, TOther)>.Some((opt._value, other._value));
        return Option<(T, TOther)>.None;
    }

    /// <summary>Combines both values when both are <c>Some</c>. Rust: <c>Option::zip_with</c>.</summary>
    public static Option<TNew> ZipWith<T, TOther, TNew>(this Option<T> opt, Option<TOther> other, Func<T, TOther, TNew> combine)
    {
        if (opt.IsSome && other.IsSome) return Option<TNew>.Some(combine(opt._value, other._value));
        return Option<TNew>.None;
    }

    /// <summary>Splits <c>Some((a, b))</c> into <c>(Some(a), Some(b))</c>; <c>None</c> gives <c>(None, None)</c>. Rust: <c>Option::unzip</c>.</summary>
    public static (Option<T1>, Option<T2>) Unzip<T1, T2>(this Option<(T1, T2)> opt)
    {
        if (opt.IsNone) return (Option<T1>.None, Option<T2>.None);
        var (first, second) = opt._value;
        return (Option<T1>.Some(first), Option<T2>.Some(second));
    }
}
