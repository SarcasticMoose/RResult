namespace RResults.Options;

/// <summary>Yields the value of a <see cref="Option{T}"/> once when <c>Some</c>, and nothing when <c>None</c>.</summary>
public struct OptionEnumerator<T>
{
    private readonly T _source;
    private bool _pending;
    private T _current = default!;

    internal OptionEnumerator(Option<T> option)
    {
        _source = option._value;
        _pending = option._isSome;
    }

    /// <summary>The yielded value; <c>default</c> before the first <see cref="MoveNext"/>.</summary>
    public readonly T Current => _current;

    /// <summary>Advances to the value; <c>false</c> once it is yielded or on <c>None</c>.</summary>
    public bool MoveNext()
    {
        if (!_pending)
        {
            _current = default!;
            return false;
        }

        _pending = false;
        _current = _source;
        return true;
    }
}
