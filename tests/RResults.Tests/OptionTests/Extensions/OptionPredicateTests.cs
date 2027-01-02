using RResults.Extensions.Functional.Options;
using RResults.Options;

namespace RResults.Tests.OptionTests.Extensions;

public class OptionPredicateTests
{
    [Test]
    public async Task IsSomeAnd_Some_ChecksPredicate_None_IsFalse()
    {
        await Assert.That(Option<int>.Some(4).IsSomeAnd(x => x > 3)).IsTrue();
        await Assert.That(Option<int>.Some(2).IsSomeAnd(x => x > 3)).IsFalse();
        await Assert.That(Option<int>.None.IsSomeAnd(x => x > 3)).IsFalse();
    }

    [Test]
    public async Task IsNoneOr_None_IsTrue_Some_ChecksPredicate()
    {
        await Assert.That(Option<int>.None.IsNoneOr(x => x > 3)).IsTrue();
        await Assert.That(Option<int>.Some(4).IsNoneOr(x => x > 3)).IsTrue();
        await Assert.That(Option<int>.Some(2).IsNoneOr(x => x > 3)).IsFalse();
    }

    [Test]
    public async Task Inspect_Some_RunsAction_ReturnsSameOption()
    {
        var seen = 0;
        var result = Option<int>.Some(5).Inspect(x => seen = x);

        await Assert.That(seen).IsEqualTo(5);
        await Assert.That(result.UnwrapOrThrow()).IsEqualTo(5);
    }

    [Test]
    public async Task Inspect_None_DoesNotRunAction_ReturnsNone()
    {
        var called = false;
        var result = Option<int>.None.Inspect(_ => called = true);

        await Assert.That(called).IsFalse();
        await Assert.That(result.IsNone).IsTrue();
    }
}
