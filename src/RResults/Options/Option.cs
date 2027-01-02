using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace RResults.Options;

/// <summary>Either <see cref="Some{T}"/> or <see cref="Options.None"/>.</summary>
[Union]
public readonly struct Option<T> : IUnion
{
    internal readonly T _value;
    internal readonly bool _isSome;

    /// <summary>Creates <c>Some</c>; <c>null</c> gives <c>None</c>.</summary>
    public Option(Some<T> some)
    {
        _value = some.Value;
        _isSome = IsNotNull(some.Value);
    }

    private static readonly bool IsNullableValueType = Nullable.GetUnderlyingType(typeof(T)) is not null;

    private static bool IsNotNull(T value)
    {
        if (!typeof(T).IsValueType)
            return value is not null;

        return !IsNullableValueType || !EqualityComparer<T>.Default.Equals(value, default!);
    }

    /// <summary>Creates an empty option.</summary>
    public Option(Options.None none)
    {
        _value = default!;
        _isSome = false;
    }

    /// <summary>Creates <c>Some</c>.</summary>
    public static Option<T> Some(T value) => new(new Some<T>(value));

    /// <summary>An empty option.</summary>
    public static Option<T> None => default;

    /// <summary>Wraps a <c>Some</c> case; <c>Some(null)</c> becomes <c>None</c>.</summary>
    public static implicit operator Option<T>(Some<T> some) => new(some);

    /// <summary>Converts the <c>None</c> case to an empty option.</summary>
    public static implicit operator Option<T>(Options.None none) => default;

    /// <summary>Whether the option is <c>Some</c>.</summary>
    public bool IsSome => _isSome;

    /// <summary>Whether the option is <c>None</c>.</summary>
    public bool IsNone => !IsSome;

    /// <summary>Always <c>true</c>: <c>default</c> is a valid <c>None</c>.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool HasValue => true;

    /// <summary>The current case, boxed.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public object Value => _isSome ? new Some<T>(_value) : new Options.None();

    /// <summary>Gets the <c>Some</c> case.</summary>
    /// <returns><c>true</c> when the option is <c>Some</c>.</returns>
    public bool TryGetValue(out Some<T> value)
    {
        value = new Some<T>(_value);
        return _isSome;
    }

    /// <summary>Gets the <c>None</c> case.</summary>
    /// <returns><c>true</c> when the option is <c>None</c>.</returns>
    public bool TryGetValue(out Options.None value)
    {
        value = default;
        return !_isSome;
    }

    /// <summary>Returns the value, or throws on <c>None</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the option is <c>None</c>.</exception>
    public T UnwrapOrThrow()
    {
        OptionExtensions.EnsureSome(IsSome);
        return _value;
    }

    /// <summary>Enumerates the value once when <c>Some</c>; allocation-free <c>foreach</c>.</summary>
    public OptionEnumerator<T> GetEnumerator() => new(this);

    /// <summary>Returns <paramref name="some"/> applied to the value, or the result of <paramref name="none"/>.</summary>
    public TResult Match<TResult>(
        Func<T, TResult> some,
        Func<TResult> none)
    {
        return IsSome
            ? some(_value!)
            : none();
    }
}
