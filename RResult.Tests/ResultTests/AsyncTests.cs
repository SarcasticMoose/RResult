using RResult.Extensions.Functional.Results;
using RResult.Results;

namespace RResult.Tests.ResultTests;

public class AsyncTests
{
    private static Result<int, TestBaseError> Ok(int value) => Result<int, TestBaseError>.Ok(value);
    private static Result<int, TestBaseError> Err(string message = "e") => Result<int, TestBaseError>.Error(new TestBaseError(message));

    private static async Task<Result<int, TestBaseError>> OkAsync(int value)
    {
        await Task.Yield();
        return Ok(value);
    }

    private static async Task<Result<int, TestBaseError>> ErrAsync(string message = "e")
    {
        await Task.Yield();
        return Err(message);
    }

    private static async Task<int> DoubleAsync(int value)
    {
        await Task.Yield();
        return value * 2;
    }

    // Result + async callback

    [Test]
    public async Task MapAsync_OnResult()
    {
        await Assert.That((await Ok(2).MapAsync(DoubleAsync)).UnwrapOrThrow()).IsEqualTo(4);
        await Assert.That((await Err().MapAsync(DoubleAsync)).IsError).IsTrue();
    }

    [Test]
    public async Task MapErrorAsync_OnResult()
    {
        var mapped = await Err("x").MapErrorAsync(e => Task.FromResult(new NewTypeError(e.Message + "!")));
        await Assert.That(mapped.UnwrapErrorOrThrow().Message).IsEqualTo("x!");
    }

    [Test]
    public async Task AndThenAsync_And_OrElseAsync_OnResult()
    {
        await Assert.That((await Ok(1).AndThenAsync(x => OkAsync(x + 1))).UnwrapOrThrow()).IsEqualTo(2);
        await Assert.That((await Err("first").AndThenAsync(x => OkAsync(x + 1))).UnwrapErrorOrThrow().Message).IsEqualTo("first");
        await Assert.That((await Err().OrElseAsync(_ => OkAsync(7))).UnwrapOrThrow()).IsEqualTo(7);
    }

    [Test]
    public async Task InspectAsync_And_UnwrapOrElseAsync_OnResult()
    {
        var seen = new List<int>();
        await Ok(3).InspectAsync(x => { seen.Add(x); return Task.CompletedTask; });
        await Err().InspectAsync(x => { seen.Add(x); return Task.CompletedTask; });

        await Assert.That(seen).IsSequenceEqualTo([3]);
        await Assert.That(await Err("abc").UnwrapOrElseAsync(e => Task.FromResult(e.Message.Length))).IsEqualTo(3);
    }

    [Test]
    public async Task MatchAsync_OnResult()
    {
        var text = await Ok(1).MatchAsync(x => Task.FromResult($"ok {x}"), e => Task.FromResult($"err {e.Message}"));
        await Assert.That(text).IsEqualTo("ok 1");
    }

    [Test]
    public async Task DefaultResult_ThrowsAsync()
    {
        await Assert.That(async () => await default(Result<int, TestBaseError>).MapAsync(DoubleAsync))
            .Throws<InvalidOperationException>();
    }

    // Task<Result> pipelines

    [Test]
    public async Task Pipeline_MixesSyncAndAsyncCallbacks()
    {
        var value = await OkAsync(1)
            .MapAsync(x => x + 1)                  // sync callback
            .MapAsync(DoubleAsync)                 // async callback
            .AndThenAsync(x => Ok(x + 1))          // sync result
            .AndThenAsync(x => OkAsync(x * 10))    // async result
            .UnwrapOrAsync(0);

        await Assert.That(value).IsEqualTo(50);
    }

    [Test]
    public async Task Pipeline_ShortCircuitsOnError()
    {
        var calls = 0;

        var result = await ErrAsync("first")
            .MapAsync(x => { calls++; return x; })
            .AndThenAsync(x => { calls++; return OkAsync(x); });

        await Assert.That(calls).IsEqualTo(0);
        await Assert.That(result.UnwrapErrorOrThrow().Message).IsEqualTo("first");
    }

    [Test]
    public async Task Pipeline_RecoversAndInspects()
    {
        var errors = new List<string>();

        var value = await ErrAsync("boom")
            .InspectErrorAsync(e => errors.Add(e.Message))
            .InspectErrorAsync(e => { errors.Add(e.Message + "2"); return Task.CompletedTask; })
            .MapErrorAsync(e => new NewTypeError(e.Message))
            .OrElseAsync(_ => Result<int, TestBaseError>.Ok(0))
            .UnwrapOrElseAsync(_ => -1);

        await Assert.That(value).IsEqualTo(0);
        await Assert.That(errors).IsSequenceEqualTo(["boom", "boom2"]);
    }

    [Test]
    public async Task MatchAsync_OnTask()
    {
        await Assert.That(await ErrAsync("x").MatchAsync(_ => "ok", e => $"err {e.Message}")).IsEqualTo("err x");
        await Assert.That(await OkAsync(2).MatchAsync(x => Task.FromResult(x * 3), _ => Task.FromResult(0))).IsEqualTo(6);
    }

    // Helpers

    [Test]
    public async Task TryAsync_CatchesException_ButRethrowsCancellation()
    {
        var ok = await AsyncResult.TryAsync(() => Task.FromResult(1), ex => new TestBaseError(ex.Message));
        var err = await AsyncResult.TryAsync<int, TestBaseError>(
            () => Task.FromException<int>(new IOException("disk")), ex => new TestBaseError(ex.Message));

        await Assert.That(ok.UnwrapOrThrow()).IsEqualTo(1);
        await Assert.That(err.UnwrapErrorOrThrow().Message).IsEqualTo("disk");
        await Assert.That(async () => await AsyncResult.TryAsync<int, TestBaseError>(
                () => Task.FromCanceled<int>(new CancellationToken(true)), _ => new TestBaseError()))
            .Throws<TaskCanceledException>();
    }

    [Test]
    public async Task TraverseAsync_StopsAtFirstError()
    {
        var processed = new List<int>();

        var ok = await new[] { 1, 2 }.TraverseAsync(x => { processed.Add(x); return OkAsync(x); });
        var err = await new[] { 3, 4, 5 }.TraverseAsync(x => { processed.Add(x); return x == 4 ? ErrAsync("four") : OkAsync(x); });

        await Assert.That(ok.UnwrapOrThrow()).IsSequenceEqualTo([1, 2]);
        await Assert.That(err.UnwrapErrorOrThrow().Message).IsEqualTo("four");
        await Assert.That(processed).IsSequenceEqualTo([1, 2, 3, 4]);
    }

    // LINQ query syntax

    [Test]
    public async Task Linq_AsyncSourceAsyncStep()
    {
        var sum = await (from a in OkAsync(1)
                         from b in OkAsync(2)
                         select a + b);

        await Assert.That(sum.UnwrapOrThrow()).IsEqualTo(3);
    }

    [Test]
    public async Task Linq_MixesSyncAndAsyncSteps()
    {
        var sum = await (from a in Ok(1)
                         from b in OkAsync(2)
                         from c in Ok(3)
                         from d in OkAsync(4)
                         select a + b + c + d);

        await Assert.That(sum.UnwrapOrThrow()).IsEqualTo(10);
    }

    [Test]
    public async Task Linq_Select_OnTask()
    {
        var doubled = await (from a in OkAsync(21) select a * 2);

        await Assert.That(doubled.UnwrapOrThrow()).IsEqualTo(42);
    }

    [Test]
    public async Task Linq_FirstErrorShortCircuits()
    {
        var reached = false;

        var result = await (from a in OkAsync(1)
                            from b in ErrAsync("stop")
                            from c in Track()
                            select a + b + c);

        await Assert.That(result.UnwrapErrorOrThrow().Message).IsEqualTo("stop");
        await Assert.That(reached).IsFalse();

        Task<Result<int, TestBaseError>> Track()
        {
            reached = true;
            return OkAsync(3);
        }
    }

    [Test]
    public async Task Linq_SyncErrorBeforeAsyncStep()
    {
        var result = await (from a in Err("sync")
                            from b in OkAsync(2)
                            select a + b);

        await Assert.That(result.UnwrapErrorOrThrow().Message).IsEqualTo("sync");
    }
}
