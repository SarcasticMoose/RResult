using RResult.Extensions.Functional.Results;
using RResult.Results;

namespace RResult.Tests.ResultTests;

public class ValueTaskChainTests
{
    private static Result<int, TestBaseError> Ok(int value) => Result<int, TestBaseError>.Ok(value);
    private static Result<int, TestBaseError> Err(string message = "e") => Result<int, TestBaseError>.Error(new TestBaseError(message));

    private static ValueTask<Result<int, TestBaseError>> CompletedOk(int value) => ValueTask.FromResult(Ok(value));

    private static async ValueTask<Result<int, TestBaseError>> YieldingOk(int value)
    {
        await Task.Yield();
        return Ok(value);
    }

    private static async Task<Result<int, TestBaseError>> YieldingTaskOk(int value)
    {
        await Task.Yield();
        return Ok(value);
    }

    [Test]
    public async Task CompletedValueTaskSource_SyncChain()
    {
        var result = await CompletedOk(2)
            .MapAsync(x => x * 10)
            .AndThenAsync(x => Ok(x + 1))
            .MapAsync(x => x.ToString());

        await Assert.That(result.UnwrapOrThrow()).IsEqualTo("21");
    }

    [Test]
    public async Task YieldingValueTaskSource_ChainsWithAsyncCallbacks()
    {
        var result = await YieldingOk(3)
            .MapAsync(x => Task.Run(() => x + 1))
            .AndThenAsync(x => Task.Run(() => Ok(x * 2)))
            .MapAsync(x => x + 0);

        await Assert.That(result.UnwrapOrThrow()).IsEqualTo(8);
    }

    [Test]
    public async Task ValueTaskCallbacks_AreUsed()
    {
        var result = await CompletedOk(5)
            .MapAsync(x => new ValueTask<int>(x * 2))
            .MapErrorAsync(e => new ValueTask<TestBaseError>(e));

        await Assert.That(result.UnwrapOrThrow()).IsEqualTo(10);
    }

    [Test]
    public async Task TaskReceiver_StillChains()
    {
        var value = await YieldingTaskOk(4)
            .MapAsync(x => x + 1)
            .UnwrapOrAsync(0);

        await Assert.That(value).IsEqualTo(5);
    }

    [Test]
    public async Task Error_ShortCircuits_CallbacksNotInvoked()
    {
        var calls = 0;

        var result = await ValueTask.FromResult(Err("boom"))
            .MapAsync(x => { calls++; return x; })
            .MapAsync(x => Task.Run(() => { calls++; return x; }))
            .AndThenAsync(x => { calls++; return Ok(x); })
            .InspectAsync(x => calls++);

        await Assert.That(calls).IsEqualTo(0);
        await Assert.That(result.UnwrapErrorOrThrow().Message).IsEqualTo("boom");
    }

    [Test]
    public async Task Error_OrElseRecovers_FromAsyncSource()
    {
        var value = await YieldingOk(0)
            .AndThenAsync(_ => Err("fail"))
            .OrElseAsync(e => ValueTask.FromResult(Ok(7)))
            .UnwrapOrElseAsync(_ => 0);

        await Assert.That(value).IsEqualTo(7);
    }

    [Test]
    public async Task Inspect_RunsOnlyOnMatchingCase()
    {
        var seen = new List<int>();
        var errors = 0;

        var result = await CompletedOk(1)
            .InspectAsync(x => seen.Add(x))
            .InspectErrorAsync(_ => errors++)
            .InspectAsync(x => Task.Run(() => seen.Add(x + 1)));

        await Assert.That(result.UnwrapOrThrow()).IsEqualTo(1);
        await Assert.That(seen).IsSequenceEqualTo(new[] { 1, 2 });
        await Assert.That(errors).IsEqualTo(0);
    }

    [Test]
    public async Task Match_SyncAndAsyncCallbacks()
    {
        var sync = await YieldingOk(9).MatchAsync(x => x, _ => -1);
        var async = await CompletedOk(9).MatchAsync(x => Task.Run(() => x * 2), _ => Task.FromResult(-1));
        var valueTask = await Err("x").MatchAsync(x => new ValueTask<int>(x), e => new ValueTask<int>(e.Message.Length));

        await Assert.That(sync).IsEqualTo(9);
        await Assert.That(async).IsEqualTo(18);
        await Assert.That(valueTask).IsEqualTo(1);
    }

    [Test]
    public async Task DefaultResult_ThrowsInvalidOperation()
    {
        var task = ValueTask.FromResult(default(Result<int, TestBaseError>)).MapAsync(x => x);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(async () => await task);
        await Assert.That(exception).IsNotNull();
    }

    [Test]
    public async Task LinqThreeFroms_MixingValueTaskTaskAndSync()
    {
        var sum = await (from a in CompletedOk(1)
                         from b in YieldingTaskOk(2)
                         from c in Ok(3)
                         from d in YieldingOk(4)
                         select a + b + c + d);

        await Assert.That(sum.UnwrapOrThrow()).IsEqualTo(10);
    }

    [Test]
    public async Task LinqValueTaskSource_FirstErrorShortCircuits()
    {
        var reached = false;

        var result = await (from a in YieldingOk(1)
                            from b in ValueTask.FromResult(Err("stop"))
                            from c in Track()
                            select a + b + c);

        await Assert.That(result.UnwrapErrorOrThrow().Message).IsEqualTo("stop");
        await Assert.That(reached).IsFalse();

        ValueTask<Result<int, TestBaseError>> Track()
        {
            reached = true;
            return CompletedOk(0);
        }
    }

    [Test]
    public async Task LinqSyncSource_AsyncNext()
    {
        var value = await (from a in Ok(2)
                           from b in YieldingTaskOk(3)
                           select a * b);

        await Assert.That(value.UnwrapOrThrow()).IsEqualTo(6);
    }
}
