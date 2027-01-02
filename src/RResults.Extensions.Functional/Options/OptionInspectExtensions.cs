using RResults.Options;

namespace RResults.Extensions.Functional.Options;

public static class OptionInspectExtensions
{
    /// <summary>Runs <paramref name="action"/> on the value if <c>Some</c>. Rust: <c>Option::inspect</c>.</summary>
    public static Option<T> Inspect<T>(this Option<T> opt, Action<T> action)
    {
        if (opt.IsSome) action(opt._value);
        return opt;
    }
}
