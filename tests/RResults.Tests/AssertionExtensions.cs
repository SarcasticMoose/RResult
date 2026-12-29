using TUnit.Assertions.Conditions;
using TUnit.Assertions.Core;
using TUnit.Assertions.Enums;

namespace RResults.Tests;

internal static class AssertionExtensions
{
    /// <summary>
    /// Asserts the same items in the same order. Uses <see cref="EqualityComparer{T}.Default"/> instead of
    /// TUnit's reflection-based structural comparison, so it is safe under Native AOT.
    /// </summary>
    public static IsEquivalentToAssertion<TCollection, TItem> IsSequenceEqualTo<TCollection, TItem>(
        this IAssertionSource<TCollection> source,
        IEnumerable<TItem> expected)
        where TCollection : IEnumerable<TItem>
        => source.IsEquivalentTo(expected, EqualityComparer<TItem>.Default, CollectionOrdering.Matching);
}
