using RResults.Extensions.Functional.Options;
using RResults.Options;

namespace RResults.Tests.OptionTests;

public class OptionCollectionTests
{
    private static Option<int> Some(int value) => Option<int>.Some(value);
    private static Option<int> None => Option<int>.None;

    // Parses numbers; anything else is None.
    private static Option<int> Parse(string s) => int.TryParse(s, out var i) ? Some(i) : None;

    // An iterator hides its length (TryGetNonEnumeratedCount is false), unlike Range(...).Select(...).
    private static IEnumerable<T> Lazy<T>(IEnumerable<T> items)
    {
        foreach (var item in items) yield return item;
    }

    // ---- Sequence ----

    [Test]
    public async Task Sequence_Array_AllSome_CollectsValues()
    {
        Option<int>[] options = [Some(1), Some(2), Some(3)];
        await Assert.That(options.Sequence().UnwrapOrThrow()).IsSequenceEqualTo([1, 2, 3]);
    }

    [Test]
    public async Task Sequence_Array_OneNone_ReturnsNone()
    {
        Option<int>[] options = [Some(1), None, Some(3)];
        await Assert.That(options.Sequence().IsNone).IsTrue();
    }

    [Test]
    public async Task Sequence_List_AllSome_CollectsValues()
    {
        var options = new List<Option<int>> { Some(4), Some(5) };
        await Assert.That(options.Sequence().UnwrapOrThrow()).IsSequenceEqualTo([4, 5]);
    }

    [Test]
    public async Task Sequence_List_OneNone_ReturnsNone()
    {
        var options = new List<Option<int>> { None, Some(5) };
        await Assert.That(options.Sequence().IsNone).IsTrue();
    }

    [Test]
    public async Task Sequence_EmptyInput_ReturnsSomeEmpty()
    {
        Option<int>[] empty = [];
        await Assert.That(empty.Sequence().UnwrapOrThrow()).IsEmpty();
        await Assert.That(Enumerable.Empty<Option<int>>().Sequence().UnwrapOrThrow()).IsEmpty();
        await Assert.That(Lazy(Enumerable.Empty<Option<int>>()).Sequence().UnwrapOrThrow()).IsEmpty();
    }

    [Test]
    public async Task Sequence_DefaultElement_IsNone()
    {
        Option<int>[] options = [Some(1), default];
        await Assert.That(options.Sequence().IsNone).IsTrue();
    }

    [Test]
    public async Task Sequence_CountKnownEnumerable_AllSome_CollectsValues()
    {
        var options = Enumerable.Range(0, 3).Select(i => Some(i * 2));
        await Assert.That(options.Sequence().UnwrapOrThrow()).IsSequenceEqualTo([0, 2, 4]);
    }

    [Test]
    public async Task Sequence_CountKnownEnumerable_OneNone_ReturnsNone()
    {
        var options = Enumerable.Range(0, 3).Select(i => i == 1 ? None : Some(i));
        await Assert.That(options.Sequence().IsNone).IsTrue();
    }

    [Test]
    public async Task Sequence_LazyEnumerable_AllSome_CollectsMoreValuesThanTheInitialBuffer()
    {
        var lazy = Lazy(Enumerable.Range(0, 100).Select(i => Some(i * 2)));
        await Assert.That(lazy.Sequence().UnwrapOrThrow()).IsSequenceEqualTo(Enumerable.Range(0, 100).Select(i => i * 2));
    }

    [Test]
    public async Task Sequence_LazyEnumerable_NoneAfterBufferGrowth_ReturnsNone()
    {
        var lazy = Lazy(Enumerable.Range(0, 100).Select(i => i == 90 ? None : Some(i)));
        await Assert.That(lazy.Sequence().IsNone).IsTrue();
    }

    [Test]
    public async Task Sequence_OneNone_StopsEnumeratingEarly()
    {
        var pulled = 0;
        var lazy = Lazy(Enumerable.Range(0, 10).Select(i =>
        {
            pulled++;
            return i == 2 ? None : Some(i);
        }));

        await Assert.That(lazy.Sequence().IsNone).IsTrue();
        await Assert.That(pulled).IsEqualTo(3);
    }

    [Test]
    public async Task Sequence_CountKnownEnumerable_OneNone_StopsEnumeratingEarly()
    {
        var pulled = 0;
        var options = Enumerable.Range(0, 10).Select(i =>
        {
            pulled++;
            return i == 2 ? None : Some(i);
        });

        await Assert.That(options.Sequence().IsNone).IsTrue();
        await Assert.That(pulled).IsEqualTo(3);
    }

    [Test]
    public async Task Sequence_Span_AllSome_CollectsValues()
    {
        Option<int>[] options = [Some(6), Some(7)];
        await Assert.That(SequenceSpan(options).UnwrapOrThrow()).IsSequenceEqualTo([6, 7]);
    }

    [Test]
    public async Task Sequence_Span_OneNone_ReturnsNone()
    {
        Option<int>[] options = [Some(6), None];
        await Assert.That(SequenceSpan(options).IsNone).IsTrue();
    }

    [Test]
    public async Task Sequence_Span_Empty_ReturnsSomeEmpty()
    {
        await Assert.That(SequenceSpan([]).UnwrapOrThrow()).IsEmpty();
    }

    private static Option<int[]> SequenceSpan(ReadOnlySpan<Option<int>> options) => options.Sequence();

    // ---- Traverse ----

    [Test]
    public async Task Traverse_Array_AllSome_CollectsValues()
    {
        var array = new[] { "1", "2", "3" };
        await Assert.That(array.Traverse(Parse).UnwrapOrThrow()).IsSequenceEqualTo([1, 2, 3]);
    }

    [Test]
    public async Task Traverse_Array_OneNone_ReturnsNone()
    {
        var array = new[] { "1", "x", "3" };
        await Assert.That(array.Traverse(Parse).IsNone).IsTrue();
    }

    [Test]
    public async Task Traverse_List_AllSome_CollectsValues()
    {
        var list = new List<string> { "1", "2", "3" };
        await Assert.That(list.Traverse(Parse).UnwrapOrThrow()).IsSequenceEqualTo([1, 2, 3]);
    }

    [Test]
    public async Task Traverse_List_OneNone_ReturnsNone()
    {
        var list = new List<string> { "1", "x" };
        await Assert.That(list.Traverse(Parse).IsNone).IsTrue();
    }

    [Test]
    public async Task Traverse_Empty_ReturnsSomeEmpty()
    {
        string[] empty = [];
        await Assert.That(empty.Traverse(Parse).UnwrapOrThrow()).IsEmpty();
        await Assert.That(Lazy(empty).Traverse(Parse).UnwrapOrThrow()).IsEmpty();
    }

    [Test]
    public async Task Traverse_LazyEnumerable_AllSome_CollectsMoreValuesThanTheInitialBuffer()
    {
        var lazy = Lazy(Enumerable.Range(0, 100).Select(i => i.ToString()));
        await Assert.That(lazy.Traverse(Parse).UnwrapOrThrow()).IsSequenceEqualTo(Enumerable.Range(0, 100));
    }

    [Test]
    public async Task Traverse_LazyEnumerable_NoneAfterBufferGrowth_ReturnsNone()
    {
        var lazy = Lazy(Enumerable.Range(0, 100).Select(i => i == 95 ? "x" : i.ToString()));
        await Assert.That(lazy.Traverse(Parse).IsNone).IsTrue();
    }

    [Test]
    public async Task Traverse_OneNone_StopsEnumeratingEarly()
    {
        var visited = new List<string>();
        var source = Lazy(new[] { "1", "x", "3", "4" });

        var result = source.Traverse(s =>
        {
            visited.Add(s);
            return Parse(s);
        });

        await Assert.That(result.IsNone).IsTrue();
        await Assert.That(visited).IsSequenceEqualTo(["1", "x"]);
    }

    [Test]
    public async Task Traverse_Span_AllSome_CollectsValues()
    {
        await Assert.That(TraverseSpan(["4", "5"]).UnwrapOrThrow()).IsSequenceEqualTo([4, 5]);
    }

    [Test]
    public async Task Traverse_Span_OneNone_ReturnsNone()
    {
        await Assert.That(TraverseSpan(["4", "x"]).IsNone).IsTrue();
    }

    private static Option<int[]> TraverseSpan(ReadOnlySpan<string> source) => source.Traverse(Parse);

    // ---- TryTraverse ----

    [Test]
    public async Task TryTraverse_AllSome_WritesDestinationAndReturnsCount()
    {
        // Spans cannot live across an await, so the span work runs in a sync helper.
        var (count, written) = TryTraverseAllSome();

        await Assert.That(count.UnwrapOrThrow()).IsEqualTo(2);
        await Assert.That(written).IsSequenceEqualTo([7, 8]);
    }

    private static (Option<int> Count, int[] Written) TryTraverseAllSome()
    {
        ReadOnlySpan<string> source = ["7", "8"];
        Span<int> destination = stackalloc int[3];
        var count = TryTraverseInto(source, destination);
        return (count, destination[..2].ToArray());
    }

    [Test]
    public async Task TryTraverse_OneNone_ReturnsNone()
    {
        ReadOnlySpan<string> source = ["7", "x"];
        Span<int> destination = stackalloc int[2];

        await Assert.That(TryTraverseInto(source, destination).IsNone).IsTrue();
    }

    [Test]
    public async Task TryTraverse_DestinationTooSmall_Throws()
    {
        ReadOnlySpan<string> source = ["1", "2"];
        Span<int> destination = stackalloc int[1];

        var threw = false;
        try { TryTraverseInto(source, destination); }
        catch (ArgumentException) { threw = true; }

        await Assert.That(threw).IsTrue();
    }

    private static Option<int> TryTraverseInto(ReadOnlySpan<string> source, Span<int> destination)
        => source.TryTraverse(destination, Parse);

    // ---- Values / FilterMap ----

    [Test]
    public async Task Values_Array_YieldsOnlySomeValues()
    {
        Option<int>[] options = [Some(1), None, Some(3), default];
        await Assert.That(options.Values().ToArray()).IsSequenceEqualTo([1, 3]);
    }

    [Test]
    public async Task Values_List_YieldsOnlySomeValues()
    {
        var options = new List<Option<int>> { None, Some(2) };
        await Assert.That(options.Values().ToArray()).IsSequenceEqualTo([2]);
    }

    [Test]
    public async Task Values_AllNone_YieldsNothing()
    {
        Option<int>[] options = [None, None];
        await Assert.That(options.Values().ToArray()).IsEmpty();
    }

    [Test]
    public async Task Values_Empty_YieldsNothing()
    {
        await Assert.That(Enumerable.Empty<Option<int>>().Values().ToArray()).IsEmpty();
    }

    [Test]
    public async Task Values_IsLazy_DoesNotEnumerateUntilIterated()
    {
        var pulled = 0;
        var source = Lazy(Enumerable.Range(0, 3).Select(i =>
        {
            pulled++;
            return Some(i);
        }));

        var values = source.Values();
        await Assert.That(pulled).IsEqualTo(0);
        await Assert.That(values.ToArray()).IsSequenceEqualTo([0, 1, 2]);
    }

    [Test]
    public async Task FilterMap_YieldsOnlySomeSelections()
    {
        var source = new[] { "1", "x", "3" };
        await Assert.That(source.FilterMap(Parse).ToArray()).IsSequenceEqualTo([1, 3]);
    }

    [Test]
    public async Task FilterMap_LazySource_YieldsLazily()
    {
        var pulled = 0;
        var source = Lazy(new[] { "1", "x", "3", "4" }).Select(s =>
        {
            pulled++;
            return s;
        });

        var first = source.FilterMap(Parse).First();

        await Assert.That(first).IsEqualTo(1);
        await Assert.That(pulled).IsEqualTo(1);
    }

    [Test]
    public async Task FilterMap_NoneSelections_YieldsNothing()
    {
        var source = new[] { "a", "b" };
        await Assert.That(source.FilterMap(Parse).ToArray()).IsEmpty();
    }
}
