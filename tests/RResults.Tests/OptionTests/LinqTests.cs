using RResults.Extensions.Functional.Options;
using RResults.Options;

namespace RResults.Tests.OptionTests;

public class LinqTests
{
    private static Option<int> Some(int value) => Option<int>.Some(value);
    private static Option<int> None => Option<int>.None;

    [Test]
    public async Task Select_Some_MapsValue()
    {
        var result = Some(2).Select(x => x * 10);
        await Assert.That(result.UnwrapOrThrow()).IsEqualTo(20);
    }

    [Test]
    public async Task Select_None_StaysNoneAndSkipsSelector()
    {
        var called = false;
        var result = None.Select(x => { called = true; return x * 10; });
        await Assert.That(result.IsNone).IsTrue();
        await Assert.That(called).IsFalse();
    }

    [Test]
    public async Task Select_NullResult_IsNone()
    {
        var result = Some(1).Select(_ => (string?)null);
        await Assert.That(result.IsNone).IsTrue();
    }

    [Test]
    public async Task Where_KeepsSomeWhenPredicateHolds_OtherwiseNone()
    {
        await Assert.That(Some(3).Where(x => x > 0).IsSome).IsTrue();
        await Assert.That(Some(-3).Where(x => x > 0).IsNone).IsTrue();
        await Assert.That(None.Where(x => x > 0).IsNone).IsTrue();
    }

    [Test]
    public async Task QuerySyntax_Some_CombinesAndFilters()
    {
        var result = from a in Some(1)
                     from b in Some(2)
                     where a > 0
                     select a + b;

        await Assert.That(result.UnwrapOrThrow()).IsEqualTo(3);
    }

    [Test]
    public async Task QuerySyntax_WhereFails_IsNone()
    {
        var result = from a in Some(-1)
                     from b in Some(2)
                     where a > 0
                     select a + b;

        await Assert.That(result.IsNone).IsTrue();
    }

    [Test]
    public async Task QuerySyntax_NoneFirst_ShortCircuits()
    {
        var secondRan = false;
        var result = from a in None
                     from b in Track(() => secondRan = true, Some(2))
                     select a + b;

        await Assert.That(result.IsNone).IsTrue();
        await Assert.That(secondRan).IsFalse();
    }

    [Test]
    public async Task QuerySyntax_NoneSecond_IsNone()
    {
        var result = from a in Some(1)
                     from b in None
                     select a + b;

        await Assert.That(result.IsNone).IsTrue();
    }

    [Test]
    public async Task SelectMany_TwoArgForm_FlattensWithoutProjection()
    {
        var result = Some(4).SelectMany(x => Option<int>.Some(x * 2));
        await Assert.That(result.UnwrapOrThrow()).IsEqualTo(8);

        var none = Some(4).SelectMany(_ => None);
        await Assert.That(none.IsNone).IsTrue();

        var fromNone = None.SelectMany(x => Option<int>.Some(x));
        await Assert.That(fromNone.IsNone).IsTrue();
    }

    [Test]
    public async Task SelectMany_ThreeArgForm_NoneSourceSkipsNext()
    {
        var called = false;
        var result = None.SelectMany(x => { called = true; return Some(x); }, (x, y) => x + y);

        await Assert.That(result.IsNone).IsTrue();
        await Assert.That(called).IsFalse();
    }

    private static Option<int> Track(Action action, Option<int> value)
    {
        action();
        return value;
    }
}
