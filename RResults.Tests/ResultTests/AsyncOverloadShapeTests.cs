using RResults.Extensions.Functional.Results;
using RResults.Extensions.Functional.Results.Async;
using RResults.Results;

namespace RResults.Tests.ResultTests;

/// <summary>
/// Each async operation has an overload per source type (<c>ValueTask</c>, <c>Task</c>) and callback type
/// (sync, <c>Task</c>, <c>ValueTask</c>), and each source takes a different path when it has already completed.
/// Every combination must give the same result.
/// </summary>
public class AsyncOverloadShapeTests
{
    private static Result<int, TestBaseError> Ok(int value) => Result<int, TestBaseError>.Ok(value);
    private static Result<int, TestBaseError> Err(string message) => Result<int, TestBaseError>.Error(new TestBaseError(message));

    private static readonly Func<Result<int, TestBaseError>, ValueTask<Result<int, TestBaseError>>>[] ValueTaskSources =
    [
        ValueTask.FromResult,
        async r => { await Task.Yield(); return r; },
    ];

    private static readonly Func<Result<int, TestBaseError>, Task<Result<int, TestBaseError>>>[] TaskSources =
    [
        Task.FromResult,
        async r => { await Task.Yield(); return r; },
    ];

    [Test]
    public async Task MapAsync_MapsTheValue()
    {
        foreach (var source in ValueTaskSources)
        {
            await Assert.That((await source(Ok(2)).MapAsync(x => x * 2)).UnwrapOrThrow()).IsEqualTo(4);
            await Assert.That((await source(Ok(2)).MapAsync(x => Task.FromResult(x * 2))).UnwrapOrThrow()).IsEqualTo(4);
            await Assert.That((await source(Ok(2)).MapAsync(x => ValueTask.FromResult(x * 2))).UnwrapOrThrow()).IsEqualTo(4);
        }
        foreach (var source in TaskSources)
        {
            await Assert.That((await source(Ok(2)).MapAsync(x => x * 2)).UnwrapOrThrow()).IsEqualTo(4);
            await Assert.That((await source(Ok(2)).MapAsync(x => Task.FromResult(x * 2))).UnwrapOrThrow()).IsEqualTo(4);
            await Assert.That((await source(Ok(2)).MapAsync(x => ValueTask.FromResult(x * 2))).UnwrapOrThrow()).IsEqualTo(4);
        }
    }

    [Test]
    public async Task MapErrorAsync_MapsTheError()
    {
        static NewTypeError Map(TestBaseError e) => new(e.Message + "!");

        foreach (var source in ValueTaskSources)
        {
            await Assert.That((await source(Err("e")).MapErrorAsync(Map)).UnwrapErrorOrThrow().Message).IsEqualTo("e!");
            await Assert.That((await source(Err("e")).MapErrorAsync(e => Task.FromResult(Map(e)))).UnwrapErrorOrThrow().Message).IsEqualTo("e!");
            await Assert.That((await source(Err("e")).MapErrorAsync(e => ValueTask.FromResult(Map(e)))).UnwrapErrorOrThrow().Message).IsEqualTo("e!");
        }
        foreach (var source in TaskSources)
        {
            await Assert.That((await source(Err("e")).MapErrorAsync(Map)).UnwrapErrorOrThrow().Message).IsEqualTo("e!");
            await Assert.That((await source(Err("e")).MapErrorAsync(e => Task.FromResult(Map(e)))).UnwrapErrorOrThrow().Message).IsEqualTo("e!");
            await Assert.That((await source(Err("e")).MapErrorAsync(e => ValueTask.FromResult(Map(e)))).UnwrapErrorOrThrow().Message).IsEqualTo("e!");
        }
    }

    [Test]
    public async Task AndThenAsync_ChainsTheNextStep()
    {
        foreach (var source in ValueTaskSources)
        {
            await Assert.That((await source(Ok(2)).AndThenAsync(x => Ok(x * 2))).UnwrapOrThrow()).IsEqualTo(4);
            await Assert.That((await source(Ok(2)).AndThenAsync(x => Task.FromResult(Ok(x * 2)))).UnwrapOrThrow()).IsEqualTo(4);
            await Assert.That((await source(Ok(2)).AndThenAsync(x => ValueTask.FromResult(Ok(x * 2)))).UnwrapOrThrow()).IsEqualTo(4);
        }
        foreach (var source in TaskSources)
        {
            await Assert.That((await source(Ok(2)).AndThenAsync(x => Ok(x * 2))).UnwrapOrThrow()).IsEqualTo(4);
            await Assert.That((await source(Ok(2)).AndThenAsync(x => Task.FromResult(Ok(x * 2)))).UnwrapOrThrow()).IsEqualTo(4);
            await Assert.That((await source(Ok(2)).AndThenAsync(x => ValueTask.FromResult(Ok(x * 2)))).UnwrapOrThrow()).IsEqualTo(4);
        }
    }

    [Test]
    public async Task OrElseAsync_RecoversFromTheError()
    {
        foreach (var source in ValueTaskSources)
        {
            await Assert.That((await source(Err("abc")).OrElseAsync(e => Ok(e.Message.Length))).UnwrapOrThrow()).IsEqualTo(3);
            await Assert.That((await source(Err("abc")).OrElseAsync(e => Task.FromResult(Ok(e.Message.Length)))).UnwrapOrThrow()).IsEqualTo(3);
            await Assert.That((await source(Err("abc")).OrElseAsync(e => ValueTask.FromResult(Ok(e.Message.Length)))).UnwrapOrThrow()).IsEqualTo(3);
        }
        foreach (var source in TaskSources)
        {
            await Assert.That((await source(Err("abc")).OrElseAsync(e => Ok(e.Message.Length))).UnwrapOrThrow()).IsEqualTo(3);
            await Assert.That((await source(Err("abc")).OrElseAsync(e => Task.FromResult(Ok(e.Message.Length)))).UnwrapOrThrow()).IsEqualTo(3);
            await Assert.That((await source(Err("abc")).OrElseAsync(e => ValueTask.FromResult(Ok(e.Message.Length)))).UnwrapOrThrow()).IsEqualTo(3);
        }
    }

    [Test]
    public async Task InspectAsync_SeesTheValue_AndPassesTheResultOn()
    {
        var seen = new List<int>();

        foreach (var source in ValueTaskSources)
        {
            await Assert.That((await source(Ok(1)).InspectAsync(x => seen.Add(x))).UnwrapOrThrow()).IsEqualTo(1);
            await Assert.That((await source(Ok(2)).InspectAsync(x => { seen.Add(x); return Task.CompletedTask; })).UnwrapOrThrow()).IsEqualTo(2);
            await Assert.That((await source(Ok(3)).InspectAsync(x => { seen.Add(x); return ValueTask.CompletedTask; })).UnwrapOrThrow()).IsEqualTo(3);
        }
        foreach (var source in TaskSources)
        {
            await Assert.That((await source(Ok(1)).InspectAsync(x => seen.Add(x))).UnwrapOrThrow()).IsEqualTo(1);
            await Assert.That((await source(Ok(2)).InspectAsync(x => { seen.Add(x); return Task.CompletedTask; })).UnwrapOrThrow()).IsEqualTo(2);
            await Assert.That((await source(Ok(3)).InspectAsync(x => { seen.Add(x); return ValueTask.CompletedTask; })).UnwrapOrThrow()).IsEqualTo(3);
        }

        await Assert.That(seen).IsSequenceEqualTo([1, 2, 3, 1, 2, 3, 1, 2, 3, 1, 2, 3]);
    }

    [Test]
    public async Task InspectErrorAsync_SeesTheError_AndPassesTheResultOn()
    {
        var seen = new List<string>();

        foreach (var source in ValueTaskSources)
        {
            await Assert.That((await source(Err("a")).InspectErrorAsync(e => seen.Add(e.Message))).IsError).IsTrue();
            await Assert.That((await source(Err("b")).InspectErrorAsync(e => { seen.Add(e.Message); return Task.CompletedTask; })).IsError).IsTrue();
            await Assert.That((await source(Err("c")).InspectErrorAsync(e => { seen.Add(e.Message); return ValueTask.CompletedTask; })).IsError).IsTrue();
        }
        foreach (var source in TaskSources)
        {
            await Assert.That((await source(Err("a")).InspectErrorAsync(e => seen.Add(e.Message))).IsError).IsTrue();
            await Assert.That((await source(Err("b")).InspectErrorAsync(e => { seen.Add(e.Message); return Task.CompletedTask; })).IsError).IsTrue();
            await Assert.That((await source(Err("c")).InspectErrorAsync(e => { seen.Add(e.Message); return ValueTask.CompletedTask; })).IsError).IsTrue();
        }

        await Assert.That(seen).IsSequenceEqualTo(["a", "b", "c", "a", "b", "c", "a", "b", "c", "a", "b", "c"]);
    }

    [Test]
    public async Task UnwrapOrAsync_ReturnsFallbackOnError()
    {
        foreach (var source in ValueTaskSources)
        {
            await Assert.That(await source(Ok(1)).UnwrapOrAsync(-1)).IsEqualTo(1);
            await Assert.That(await source(Err("e")).UnwrapOrAsync(-1)).IsEqualTo(-1);
        }
        foreach (var source in TaskSources)
        {
            await Assert.That(await source(Ok(1)).UnwrapOrAsync(-1)).IsEqualTo(1);
            await Assert.That(await source(Err("e")).UnwrapOrAsync(-1)).IsEqualTo(-1);
        }
    }

    [Test]
    public async Task UnwrapOrElseAsync_ComputesFallbackFromTheError()
    {
        foreach (var source in ValueTaskSources)
        {
            await Assert.That(await source(Err("abc")).UnwrapOrElseAsync(e => e.Message.Length)).IsEqualTo(3);
            await Assert.That(await source(Err("abc")).UnwrapOrElseAsync(e => Task.FromResult(e.Message.Length))).IsEqualTo(3);
            await Assert.That(await source(Err("abc")).UnwrapOrElseAsync(e => ValueTask.FromResult(e.Message.Length))).IsEqualTo(3);
        }
        foreach (var source in TaskSources)
        {
            await Assert.That(await source(Err("abc")).UnwrapOrElseAsync(e => e.Message.Length)).IsEqualTo(3);
            await Assert.That(await source(Err("abc")).UnwrapOrElseAsync(e => Task.FromResult(e.Message.Length))).IsEqualTo(3);
            await Assert.That(await source(Err("abc")).UnwrapOrElseAsync(e => ValueTask.FromResult(e.Message.Length))).IsEqualTo(3);
        }
    }

    [Test]
    public async Task MatchAsync_CallsTheHandlerForTheCurrentCase()
    {
        foreach (var source in ValueTaskSources)
        {
            await Assert.That(await source(Ok(2)).MatchAsync(x => x * 10, e => -1)).IsEqualTo(20);
            await Assert.That(await source(Err("abc")).MatchAsync(x => Task.FromResult(x), e => Task.FromResult(e.Message.Length))).IsEqualTo(3);
            await Assert.That(await source(Ok(2)).MatchAsync(x => ValueTask.FromResult(x * 10), e => ValueTask.FromResult(-1))).IsEqualTo(20);
        }
        foreach (var source in TaskSources)
        {
            await Assert.That(await source(Ok(2)).MatchAsync(x => x * 10, e => -1)).IsEqualTo(20);
            await Assert.That(await source(Err("abc")).MatchAsync(x => Task.FromResult(x), e => Task.FromResult(e.Message.Length))).IsEqualTo(3);
            await Assert.That(await source(Ok(2)).MatchAsync(x => ValueTask.FromResult(x * 10), e => ValueTask.FromResult(-1))).IsEqualTo(20);
        }
    }

    [Test]
    public async Task QuerySyntax_CombinesEverySourceAndStepShape()
    {
        foreach (var source in ValueTaskSources)
        {
            await Assert.That((await (from a in source(Ok(1)) select a * 10)).UnwrapOrThrow()).IsEqualTo(10);
            await Assert.That((await (from a in source(Ok(1)) from b in Ok(2) select a + b)).UnwrapOrThrow()).IsEqualTo(3);
            await Assert.That((await (from a in source(Ok(1)) from b in Task.FromResult(Ok(2)) select a + b)).UnwrapOrThrow()).IsEqualTo(3);
            await Assert.That((await (from a in source(Ok(1)) from b in ValueTask.FromResult(Ok(2)) select a + b)).UnwrapOrThrow()).IsEqualTo(3);
        }
        foreach (var source in TaskSources)
        {
            await Assert.That((await (from a in source(Ok(1)) select a * 10)).UnwrapOrThrow()).IsEqualTo(10);
            await Assert.That((await (from a in source(Ok(1)) from b in Ok(2) select a + b)).UnwrapOrThrow()).IsEqualTo(3);
            await Assert.That((await (from a in source(Ok(1)) from b in Task.FromResult(Ok(2)) select a + b)).UnwrapOrThrow()).IsEqualTo(3);
            await Assert.That((await (from a in source(Ok(1)) from b in ValueTask.FromResult(Ok(2)) select a + b)).UnwrapOrThrow()).IsEqualTo(3);
        }
    }
}
