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

    /// <summary>Allocation-free enumerator over the option's value, if any.</summary>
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

        /// <summary>The current value.</summary>
        public readonly T Current => _current;

        readonly object? IEnumerator.Current => _current;

        /// <summary>Moves to the value; returns <c>false</c> once it has been read or when there is none.</summary>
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

        /// <summary>Moves back to before the value.</summary>
        public void Reset()
        {
            _pending = _hasValue;
            _current = default!;
        }

        /// <summary>Does nothing; the enumerator holds no resources.</summary>
        public readonly void Dispose()
        {
        }
    }
}
