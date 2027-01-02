using System.Collections;

namespace RResults.Extensions.Functional.Options;

/// <summary>Zero or one values, returned by <c>AsEnumerable</c>. <c>foreach</c> uses the struct <see cref="Enumerator"/>.</summary>
public readonly struct OptionEnumerable<T> : IEnumerable<T>
{
    private readonly bool _hasValue;
    private readonly T _value;

    internal OptionEnumerable(bool hasValue, T value)
    {
        _hasValue = hasValue;
        _value = value;
    }

    /// <summary>Allocation-free enumerator for <c>foreach</c>.</summary>
    public Enumerator GetEnumerator() => new(_hasValue, _value);

    IEnumerator<T> IEnumerable<T>.GetEnumerator() => GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public struct Enumerator : IEnumerator<T>
    {
        private readonly bool _hasValue;
        private readonly T _value;
        private bool _pending;
        private T _current = default!;

        internal Enumerator(bool hasValue, T value)
        {
            _hasValue = hasValue;
            _value = value;
            _pending = hasValue;
        }

        public readonly T Current => _current;

        readonly object? IEnumerator.Current => _current;

        public bool MoveNext()
        {
            if (!_pending)
            {
                _current = default!;
                return false;
            }

            _pending = false;
            _current = _value;
            return true;
        }

        public void Reset()
        {
            _pending = _hasValue;
            _current = default!;
        }

        public readonly void Dispose()
        {
        }
    }
}
