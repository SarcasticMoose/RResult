using RResults.Extensions.Functional.Options;
using RResults.Extensions.Functional.Options.Async;
using RResults.Options;

namespace RResults.Tests.OptionTests;

public class AsyncTests
{
    private static Option<int> Some(int value) => Option<int>.Some(value);
    private static Option<int> None => Option<int>.None;

    private static async ValueTask<int> YieldingValue(int value)
    {
        await Task.Yield();
        return value;
    }

    [Test]
    public async Task MapAsync_SomeAndNone()
    {
        await Assert.That((await Some(2).MapAsync(x => ValueTask.FromResult(x * 2))).UnwrapOrThrow()).IsEqualTo(4);
        await Assert.That((await Some(2).MapAsync(x => ValueTask.FromResult(x * 2))).UnwrapOrThrow()).IsEqualTo(4);
        await Assert.That((await Some(2).MapAsync(async x => await YieldingValue(x) * 2)).UnwrapOrThrow()).IsEqualTo(4);
        await Assert.That((await None.MapAsync(async x => await YieldingValue(x))).IsNone).IsTrue();
    }

    [Test]
    public async Task MapAsync_NullResult_IsNone()
    {
        var result = await Some(1).MapAsync(_ => ValueTask.FromResult<string?>(null));
        await Assert.That(result.IsNone).IsTrue();
    }

    [Test]
    public async Task AndThenAsync_SomeAndNone()
    {
        await Assert.That((await Some(3).AndThenAsync(x => ValueTask.FromResult(Option<int>.Some(x + 1)))).UnwrapOrThrow()).IsEqualTo(4);
        await Assert.That((await Some(3).AndThenAsync(x => ValueTask.FromResult(Option<int>.None))).IsNone).IsTrue();
        await Assert.That((await None.AndThenAsync(x => ValueTask.FromResult(Option<int>.Some(x)))).IsNone).IsTrue();
    }

    [Test]
    public async Task OrElseAsync_RecoversNoneOnly()
    {
        await Assert.That((await Some(1).OrElseAsync(() => ValueTask.FromResult(Option<int>.Some(9)))).UnwrapOrThrow()).IsEqualTo(1);
        await Assert.That((await None.OrElseAsync(() => ValueTask.FromResult(Option<int>.Some(9)))).UnwrapOrThrow()).IsEqualTo(9);
        await Assert.That((await None.OrElseAsync(() => ValueTask.FromResult(Option<int>.Some(8)))).UnwrapOrThrow()).IsEqualTo(8);
    }

    [Test]
    public async Task FilterAsync_KeepsOrDrops()
    {
        await Assert.That((await Some(4).FilterAsync(x => ValueTask.FromResult(x > 3))).IsSome).IsTrue();
        await Assert.That((await Some(4).FilterAsync(x => ValueTask.FromResult(x > 5))).IsNone).IsTrue();
        await Assert.That((await Some(4).FilterAsync(async x => await YieldingValue(x) > 5)).IsNone).IsTrue();
        await Assert.That((await None.FilterAsync(x => ValueTask.FromResult(true))).IsNone).IsTrue();
    }

    [Test]
    public async Task InspectAsync_RunsOnlyOnSome()
    {
        var seen = 0;
        var same = await Some(7).InspectAsync(async x => { seen = await YieldingValue(x); });
        await Assert.That(same.UnwrapOrThrow()).IsEqualTo(7);
        await Assert.That(seen).IsEqualTo(7);

        var ran = false;
        await None.InspectAsync(x => { ran = true; return ValueTask.CompletedTask; });
        await Assert.That(ran).IsFalse();

        await Some(1).InspectAsync(_ => ValueTask.CompletedTask);
    }

    [Test]
    public async Task UnwrapOrElseAsync_SomeAndNone()
    {
        await Assert.That(await Some(1).UnwrapOrElseAsync(() => ValueTask.FromResult(5))).IsEqualTo(1);
        await Assert.That(await None.UnwrapOrElseAsync(() => ValueTask.FromResult(5))).IsEqualTo(5);
        await Assert.That(await None.UnwrapOrElseAsync(async () => await YieldingValue(6))).IsEqualTo(6);
        await Assert.That(await None.UnwrapOrElseAsync(() => ValueTask.FromResult(7))).IsEqualTo(7);
    }

    [Test]
    public async Task MatchAsync_ValueTaskCallbacks_BindToValueTaskOverload()
    {
        // An async lambda binds to the ValueTask overload (priority 1), so the result is a ValueTask.
        ValueTask<string> pending = Some(2).MatchAsync(async x => $"some {await YieldingValue(x)}", async () => "none");
        await Assert.That(await pending).IsEqualTo("some 2");

        await Assert.That(await None.MatchAsync(x => ValueTask.FromResult($"some {x}"), () => ValueTask.FromResult("none"))).IsEqualTo("none");
    }

    [Test]
    public async Task SynchronousBranches_CompleteSynchronously()
    {
        await Assert.That(None.MapAsync(x => ValueTask.FromResult(x)).IsCompletedSuccessfully).IsTrue();
        await Assert.That(None.AndThenAsync(x => ValueTask.FromResult(Option<int>.Some(x))).IsCompletedSuccessfully).IsTrue();
        await Assert.That(None.OrElseAsync(() => ValueTask.FromResult(Option<int>.Some(1))).IsCompletedSuccessfully).IsTrue();
        await Assert.That(Some(1).OrElseAsync(() => ValueTask.FromResult(Option<int>.Some(1))).IsCompletedSuccessfully).IsTrue();
        await Assert.That(None.FilterAsync(x => ValueTask.FromResult(true)).IsCompletedSuccessfully).IsTrue();
        await Assert.That(None.InspectAsync(x => ValueTask.CompletedTask).IsCompletedSuccessfully).IsTrue();
        await Assert.That(None.UnwrapOrElseAsync(() => ValueTask.FromResult(1)).IsCompletedSuccessfully).IsTrue();
        await Assert.That(Some(1).MapAsync(x => ValueTask.FromResult(x)).IsCompletedSuccessfully).IsTrue();
    }

    [Test]
    public async Task YieldingCallback_DoesNotCompleteSynchronously()
    {
        await Assert.That(None.OrElseAsync(async () => await YieldingSome(1)).IsCompletedSuccessfully).IsFalse();
        await Assert.That(None.UnwrapOrElseAsync(async () => await YieldingValue(1)).IsCompletedSuccessfully).IsFalse();
    }

    [Test]
    public async Task ValueTaskChain_MapThenAndThen_WithSyncAndAsyncCallbacks()
    {
        var result = await ValueTask.FromResult(Some(2))
            .MapAsync(x => x * 10)
            .AndThenAsync(x => Option<int>.Some(x + 1))
            .MapAsync(async x => (await YieldingValue(x)).ToString());

        await Assert.That(result.UnwrapOrThrow()).IsEqualTo("21");
    }

    [Test]
    public async Task ValueTaskChain_YieldingSource_ChainsWithAsyncCallbacks()
    {
        var source = YieldingSome(3);

        var result = await source
            .AndThenAsync(async x => Option<int>.Some(await YieldingValue(x) * 2))
            .OrElseAsync(() => ValueTask.FromResult(Option<int>.Some(0)))
            .MapAsync(x => YieldingValue(x + 1));

        await Assert.That(result.UnwrapOrThrow()).IsEqualTo(7);
    }

    [Test]
    public async Task ValueTaskChain_UnwrapAndMatch()
    {
        await Assert.That(await ValueTask.FromResult(None).UnwrapOrAsync(4)).IsEqualTo(4);
        await Assert.That(await ValueTask.FromResult(Some(3)).UnwrapOrElseAsync(() => 0)).IsEqualTo(3);
        await Assert.That(await ValueTask.FromResult(None).UnwrapOrElseAsync(async () => await YieldingValue(5))).IsEqualTo(5);
        await Assert.That(await ValueTask.FromResult(Some(3)).MatchAsync(x => x + 1, () => 0)).IsEqualTo(4);
        await Assert.That(await YieldingSome(3).MatchAsync(async x => await YieldingValue(x), async () => -1)).IsEqualTo(3);
    }

    [Test]
    public async Task ValueTaskChain_InspectAndOrElse()
    {
        var seen = 0;
        var result = await ValueTask.FromResult(Some(9))
            .InspectAsync(x => seen = x)
            .OrElseAsync(() => Option<int>.Some(0));

        await Assert.That(result.UnwrapOrThrow()).IsEqualTo(9);
        await Assert.That(seen).IsEqualTo(9);
    }

    [Test]
    public async Task AsyncLinq_ValueTaskSources_ComposeWithQuerySyntax()
    {
        var fromValueTasks = await (from a in ValueTask.FromResult(Some(1))
                               from b in ValueTask.FromResult(Some(2))
                               select a + b);
        await Assert.That(fromValueTasks.UnwrapOrThrow()).IsEqualTo(3);

        var mixed = await (from a in YieldingSome(4)
                           from b in Some(1)
                           select a * b);
        await Assert.That(mixed.UnwrapOrThrow()).IsEqualTo(4);

        var asyncStep = await (from a in Some(5)
                               from b in YieldingSome(a)
                               select a - b);
        await Assert.That(asyncStep.UnwrapOrThrow()).IsEqualTo(0);

        var shortCircuit = await (from a in ValueTask.FromResult(None)
                                  from b in YieldingSome(1)
                                  select a + b);
        await Assert.That(shortCircuit.IsNone).IsTrue();
    }

    private static async ValueTask<Option<int>> YieldingSome(int value)
    {
        await Task.Yield();
        return Option<int>.Some(value);
    }
}
