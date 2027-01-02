using RResults.Extensions.Functional.Options;
using RResults.Extensions.Functional.Options.Async;
using RResults.Options;

namespace RResults.Tests.OptionTests;

public class OptionTraverseAsyncTests
{
    private static Option<int> Some(int value) => Option<int>.Some(value);
    private static Option<int> None => Option<int>.None;

    private static async ValueTask<Option<int>> SomeValueAsync(int value)
    {
        await Task.Yield();
        return Some(value);
    }

    private static async ValueTask<Option<int>> NoneValueAsync()
    {
        await Task.Yield();
        return None;
    }

    private static ValueTask<Option<int>> SomeNow(int value) => new(Some(value));

    private static ValueTask<Option<int>> NoneNow() => new(None);

    [Test]
    public async Task TraverseAsync_ValueTask_AllSome_CollectsValues()
    {
        var result = await new[] { 4, 5 }.TraverseAsync(SomeValueAsync);
        await Assert.That(result.UnwrapOrThrow()).IsSequenceEqualTo([4, 5]);
    }

    [Test]
    public async Task TraverseAsync_ValueTask_OneNone_ReturnsNone()
    {
        var result = await new[] { 4, 5 }.TraverseAsync(x => x == 5 ? NoneValueAsync() : SomeValueAsync(x));
        await Assert.That(result.IsNone).IsTrue();
    }

    [Test]
    public async Task TraverseAsync_ValueTask_CompletedSynchronously_AllSome_CollectsValues()
    {
        var result = await new[] { 1, 2, 3 }.TraverseAsync(SomeNow);
        await Assert.That(result.UnwrapOrThrow()).IsSequenceEqualTo([1, 2, 3]);
    }

    [Test]
    public async Task TraverseAsync_ValueTask_CompletedSynchronously_OneNone_ReturnsNone()
    {
        var result = await new[] { 1, 2, 3 }.TraverseAsync(x => x == 1 ? NoneNow() : SomeNow(x));
        await Assert.That(result.IsNone).IsTrue();
    }

    [Test]
    public async Task TraverseAsync_Empty_ReturnsSomeEmpty()
    {
        var result = await Array.Empty<int>().TraverseAsync(SomeValueAsync);
        await Assert.That(result.UnwrapOrThrow()).IsEmpty();
    }

    [Test]
    public async Task TraverseAsync_StopsAtFirstNone()
    {
        var processed = new List<int>();

        var ok = await new[] { 1, 2 }.TraverseAsync(x =>
        {
            processed.Add(x);
            return SomeValueAsync(x);
        });
        var none = await new[] { 3, 4, 5 }.TraverseAsync(x =>
        {
            processed.Add(x);
            return x == 4 ? NoneValueAsync() : SomeValueAsync(x);
        });

        await Assert.That(ok.UnwrapOrThrow()).IsSequenceEqualTo([1, 2]);
        await Assert.That(none.IsNone).IsTrue();
        await Assert.That(processed).IsSequenceEqualTo([1, 2, 3, 4]);
    }

    [Test]
    public async Task TraverseAsync_LazyEnumerable_AsyncSelector_CollectsValues()
    {
        var lazy = Lazy(Enumerable.Range(0, 50));
        var result = await lazy.TraverseAsync(SomeValueAsync);
        await Assert.That(result.UnwrapOrThrow()).IsSequenceEqualTo(Enumerable.Range(0, 50));
    }

    [Test]
    public async Task TraverseAsync_LazyEnumerable_NoneMidway_ReturnsNone()
    {
        var lazy = Lazy(Enumerable.Range(0, 50));
        var result = await lazy.TraverseAsync(x => x == 40 ? NoneValueAsync() : SomeValueAsync(x));
        await Assert.That(result.IsNone).IsTrue();
    }

    private static IEnumerable<T> Lazy<T>(IEnumerable<T> items)
    {
        foreach (var item in items) yield return item;
    }
}
