using RResults.Options;

namespace RResults.Extensions.Functional.Options;

/// <summary><c>Match</c> with a state argument passed to both callbacks, so they need no closure.</summary>
public static class OptionStateExtensions
{
    /// <summary>Maps both cases, passing <paramref name="state"/> to each. Rust: <c>Option::map_or_else</c>.</summary>
    public static TResult Match<T, TState, TResult>(
        this Option<T> opt,
        TState state,
        Func<T, TState, TResult> some,
        Func<TState, TResult> none)
        where TState : allows ref struct
        => opt.IsSome ? some(opt._value, state) : none(state);
}
