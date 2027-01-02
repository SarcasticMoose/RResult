using RResults.Extensions.Functional.Options;
using RResults.Extensions.Functional.Options.Async;
using RResults.Options;

namespace RResults.Tests.OptionTests;

public class TaskOptionTests
{
    private static Option<int> Some(int value) => Option<int>.Some(value);
    private static Option<int> None => Option<int>.None;

    private static async Task<Option<int>> SomeLater(int value)
    {
        await Task.Yield();
        return Option<int>.Some(value);
    }

    private static async Task<Option<int>> NoneLater()
    {
        await Task.Yield();
        return Option<int>.None;
    }

    [Test]
    public async Task TaskCallbacks_OnOption()
    {
        await Assert.That((await Some(2).MapAsync(x => Task.FromResult(x * 2))).UnwrapOrThrow()).IsEqualTo(4);
        await Assert.That((await Some(2).AndThenAsync(x => SomeLater(x + 1))).UnwrapOrThrow()).IsEqualTo(3);
        await Assert.That((await None.OrElseAsync(() => SomeLater(9))).UnwrapOrThrow()).IsEqualTo(9);
        await Assert.That((await Some(2).FilterAsync(x => Task.FromResult(x > 5))).IsNone).IsTrue();
        await Assert.That(await None.UnwrapOrElseAsync(() => Task.FromResult(7))).IsEqualTo(7);
        await Assert.That(await Some(1).MatchAsync(x => Task.FromResult(x * 10), () => Task.FromResult(0))).IsEqualTo(10);

        var seen = 0;
        await Some(5).InspectAsync(x => { seen = x; return Task.CompletedTask; });
        await Assert.That(seen).IsEqualTo(5);
    }

    [Test]
    public async Task TaskSource_ChainsWithSyncAndAsyncSteps()
    {
        var value = await SomeLater(2)
            .MapAsync(x => x + 1)
            .AndThenAsync(x => SomeLater(x * 2))
            .FilterAsync(x => x == 6)
            .MatchAsync(x => x, () => -1);

        await Assert.That(value).IsEqualTo(6);
    }

    [Test]
    public async Task TaskSource_None_SkipsSteps()
    {
        var calls = 0;
        var value = await NoneLater()
            .MapAsync(x => { calls++; return x; })
            .InspectAsync(_ => calls++)
            .UnwrapOrAsync(42);

        await Assert.That(value).IsEqualTo(42);
        await Assert.That(calls).IsEqualTo(0);
    }

    [Test]
    public async Task FilterAsync_OnValueTaskSource()
    {
        var kept = await new ValueTask<Option<int>>(Some(4)).FilterAsync(x => x % 2 == 0);
        var dropped = await new ValueTask<Option<int>>(Some(3)).FilterAsync(async x =>
        {
            await Task.Yield();
            return x % 2 == 0;
        });

        await Assert.That(kept.UnwrapOrThrow()).IsEqualTo(4);
        await Assert.That(dropped.IsNone).IsTrue();
    }

    [Test]
    public async Task QuerySyntax_OnTaskSource()
    {
        var sum = await (from a in SomeLater(1)
                         from b in Some(2)
                         from c in SomeLater(3)
                         select a + b + c);

        var none = await (from a in SomeLater(1)
                          from b in NoneLater()
                          select a + b);

        await Assert.That(sum.UnwrapOrThrow()).IsEqualTo(6);
        await Assert.That(none.IsNone).IsTrue();
    }

    [Test]
    public async Task TraverseAsync_TaskSelector()
    {
        var all = await new[] { 1, 2, 3 }.TraverseAsync(x => SomeLater(x * 2));
        var stopped = await new[] { 1, 2, 3 }.TraverseAsync(x => x == 2 ? NoneLater() : SomeLater(x));

        await Assert.That(all.UnwrapOrThrow()).IsEquivalentTo(new[] { 2, 4, 6 });
        await Assert.That(stopped.IsNone).IsTrue();
    }
}
