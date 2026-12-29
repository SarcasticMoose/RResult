using RResults.Extensions.Functional.Results;
using RResults.Extensions.Functional.Results.Async;
using RResults.Results;

namespace RResults.Tests.ResultTests;

public class CollectionAllocationTests
{
    private static Result<int, TestBaseError> Ok(int value) => Result<int, TestBaseError>.Ok(value);
    private static Result<int, TestBaseError> Err(string message = "e") => Result<int, TestBaseError>.Error(new TestBaseError(message));
    private static Result<int, TestBaseError> Parse(string s) => int.TryParse(s, out var i) ? Ok(i) : Err(s);

    // An iterator hides its length (TryGetNonEnumeratedCount is false), unlike Range(...).Select(...).
    private static IEnumerable<T> Lazy<T>(IEnumerable<T> items)
    {
        foreach (var item in items) yield return item;
    }

    [Test]
    public async Task Traverse_List_CollectsValues()
    {
        var list = new List<string> { "1", "2", "3" };
        await Assert.That(list.Traverse(Parse).UnwrapOrThrow()).IsSequenceEqualTo([1, 2, 3]);
    }

    [Test]
    public async Task Traverse_Array_CollectsValues()
    {
        var array = new[] { "1", "2", "3" };
        await Assert.That(array.Traverse(Parse).UnwrapOrThrow()).IsSequenceEqualTo([1, 2, 3]);
    }

    [Test]
    public async Task Traverse_ReadOnlySpan_CollectsValues()
    {
        ReadOnlySpan<string> span = ["4", "5"];
        await Assert.That(span.Traverse(Parse).UnwrapOrThrow()).IsSequenceEqualTo([4, 5]);
    }

    [Test]
    public async Task Sequence_CountKnownEnumerable_CollectsValuesOrFirstError()
    {
        var ok = Enumerable.Range(0, 3).Select(i => Ok(i * 2));
        var failing = Enumerable.Range(0, 3).Select(i => i == 1 ? Err("one") : Ok(i));

        await Assert.That(ok.Sequence().UnwrapOrThrow()).IsSequenceEqualTo([0, 2, 4]);
        await Assert.That(failing.Sequence().UnwrapErrorOrThrow().Message).IsEqualTo("one");
    }

    [Test]
    public async Task Sequence_LazyEnumerable_CollectsMoreValuesThanTheInitialBuffer()
    {
        var lazy = Lazy(Enumerable.Range(0, 100).Select(i => Ok(i * 2)));

        await Assert.That(lazy.Sequence().UnwrapOrThrow()).IsSequenceEqualTo(Enumerable.Range(0, 100).Select(i => i * 2));
    }

    [Test]
    public async Task Sequence_LazyEnumerable_ErrorAfterBufferGrowth_ReturnsError()
    {
        var lazy = Lazy(Enumerable.Range(0, 40).Select(i => i == 35 ? Err("late") : Ok(i)));

        await Assert.That(lazy.Sequence().UnwrapErrorOrThrow().Message).IsEqualTo("late");
    }

    [Test]
    public async Task Traverse_HashSet_CountKnownPath()
    {
        var set = new HashSet<int> { 1, 2, 3 };
        var values = set.Traverse(i => Ok(i * 10)).UnwrapOrThrow();
        await Assert.That(values.Length).IsEqualTo(3);
        await Assert.That(values.Order()).IsSequenceEqualTo([10, 20, 30]);
    }

    [Test]
    public async Task Traverse_EmptySource_ReturnsEmptyArray()
    {
        await Assert.That(new List<string>().Traverse(Parse).UnwrapOrThrow()).IsEmpty();
        await Assert.That(Enumerable.Empty<string>().Select(s => s).Traverse(Parse).UnwrapOrThrow()).IsEmpty();
        await Assert.That(Lazy(Array.Empty<string>()).Traverse(Parse).UnwrapOrThrow()).IsEmpty();
    }

    [Test]
    public async Task Traverse_StopsAtFirstError_OnEveryPath()
    {
        var calls = 0;
        Result<int, TestBaseError> Step(string s) { calls++; return Parse(s); }

        var result = new List<string> { "1", "x", "3" }.Traverse(Step);
        await Assert.That(result.UnwrapErrorOrThrow().Message).IsEqualTo("x");
        await Assert.That(calls).IsEqualTo(2);

        calls = 0;
        result = Enumerable.Range(0, 5).Select(i => i == 1 ? "x" : i.ToString()).Traverse(Step);
        await Assert.That(result.IsError).IsTrue();
        await Assert.That(calls).IsEqualTo(2);

        calls = 0;
        result = Lazy(["1", "x", "3"]).Traverse(Step);
        await Assert.That(result.IsError).IsTrue();
        await Assert.That(calls).IsEqualTo(2);
    }

    [Test]
    public async Task Sequence_OverloadsAgree()
    {
        var array = new[] { Ok(1), Ok(2) };
        await Assert.That(array.Sequence().UnwrapOrThrow()).IsSequenceEqualTo([1, 2]);
        ReadOnlySpan<Result<int, TestBaseError>> span = array;
        await Assert.That(span.Sequence().UnwrapOrThrow()).IsSequenceEqualTo([1, 2]);
        await Assert.That(new List<Result<int, TestBaseError>> { Ok(1), Err("first"), Err("second") }.Sequence().UnwrapErrorOrThrow().Message).IsEqualTo("first");
    }

    [Test]
    public async Task TryTraverse_Success_WritesDestination()
    {
        ReadOnlySpan<string> source = ["1", "2", "3"];
        Span<int> destination = stackalloc int[4];
        var result = source.TryTraverse(destination, Parse);
        var written = result.UnwrapOrThrow();
        var copy = destination[..written].ToArray();
        await Assert.That(written).IsEqualTo(3);
        await Assert.That(copy).IsSequenceEqualTo([1, 2, 3]);
    }

    [Test]
    public async Task TryTraverse_Error_ReturnsFirstError()
    {
        ReadOnlySpan<string> source = ["1", "x", "3"];
        Span<int> destination = stackalloc int[3];
        var message = source.TryTraverse(destination, Parse).UnwrapErrorOrThrow().Message;
        await Assert.That(message).IsEqualTo("x");
    }

    [Test]
    public async Task TryTraverse_DestinationTooSmall_Throws()
    {
        var source = new[] { "1", "2" };
        var destination = new int[1];
        var threw = false;
        try { source.AsSpan().TryTraverse(destination.AsSpan(), Parse); }
        catch (ArgumentException) { threw = true; }
        await Assert.That(threw).IsTrue();
    }

    [Test]
    public async Task Select_Works_AndDefaultThrows()
    {
        await Assert.That(Ok(2).Select(x => x + 1).UnwrapOrThrow()).IsEqualTo(3);
        await Assert.That(() => default(Result<int, TestBaseError>).Select(x => x)).Throws<InvalidOperationException>();
    }

    [Test]
    public async Task LinqQuery_SelectMany_ErrorShortCircuits_NextNotCalled()
    {
        var calls = new List<int>();
        var result = from a in Err("first")
                     from b in Track(calls)
                     select a + b;
        await Assert.That(result.UnwrapErrorOrThrow().Message).IsEqualTo("first");
        await Assert.That(calls.Count).IsEqualTo(0);
    }

    private static Result<int, TestBaseError> Track(List<int> calls)
    {
        calls.Add(1);
        return Ok(1);
    }
}
