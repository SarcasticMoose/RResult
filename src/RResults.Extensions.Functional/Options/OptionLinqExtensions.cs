using RResults.Options;

namespace RResults.Extensions.Functional.Options;

/// <summary>LINQ query syntax for <see cref="Option{T}"/>; <c>None</c> short-circuits every step.</summary>
public static class OptionLinqExtensions
{
    /// <summary>Maps the value. Used by <c>select</c>. A <c>null</c> result gives <c>None</c>.</summary>
    public static Option<TNew> Select<T, TNew>(this Option<T> option, Func<T, TNew> selector)
    {
        if (option._isSome) return Option<TNew>.Some(selector(option._value));
        return default;
    }

    /// <summary>Chains an option that depends on the value (flattening, no projection). Used by <c>from ... from</c>.</summary>
    public static Option<TNext> SelectMany<T, TNext>(this Option<T> option, Func<T, Option<TNext>> next)
    {
        if (option._isSome) return next(option._value);
        return default;
    }

    /// <summary>Chains a second option and projects both values. Used by <c>from ... from ... select</c>.</summary>
    public static Option<TNew> SelectMany<T, TNext, TNew>(this Option<T> option, Func<T, Option<TNext>> next, Func<T, TNext, TNew> projector)
    {
        if (!option._isSome) return default;

        var value = option._value;
        var inner = next(value);
        if (inner._isSome) return Option<TNew>.Some(projector(value, inner._value));
        return default;
    }

    /// <summary>Keeps the value while <paramref name="predicate"/> holds. Used by <c>where</c>.</summary>
    public static Option<T> Where<T>(this Option<T> option, Func<T, bool> predicate)
    {
        if (option._isSome && predicate(option._value)) return option;
        return default;
    }
}
