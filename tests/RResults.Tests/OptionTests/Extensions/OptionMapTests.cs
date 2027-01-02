using RResults.Extensions.Functional.Options;
using RResults.Options;

namespace RResults.Tests.OptionTests.Extensions;

public class OptionMapTests
{
    [Test]
    public async Task Map_Some_TransformsValue()
    {
        var result = Option<int>.Some(2).Map(x => x.ToString());
        await Assert.That(result.UnwrapOrThrow()).IsEqualTo("2");
    }

    [Test]
    public async Task Map_None_ReturnsNone_AndDoesNotCallFunction()
    {
        var called = false;
        var result = Option<int>.None.Map(x => { called = true; return x; });

        await Assert.That(result.IsNone).IsTrue();
        await Assert.That(called).IsFalse();
    }

    [Test]
    public async Task Map_ReturningNull_YieldsNone()
    {
        var result = Option<int>.Some(1).Map(_ => (string?)null);
        await Assert.That(result.IsNone).IsTrue();
    }

    [Test]
    public async Task MapOr_Some_UsesFunction_None_UsesDefault()
    {
        await Assert.That(Option<int>.Some(2).MapOr("none", x => x.ToString())).IsEqualTo("2");
        await Assert.That(Option<int>.None.MapOr("none", x => x.ToString())).IsEqualTo("none");
    }

    [Test]
    public async Task MapOrElse_Some_UsesFunction_None_UsesDefaultFunction()
    {
        await Assert.That(Option<int>.Some(2).MapOrElse(() => -1, x => x * 10)).IsEqualTo(20);
        await Assert.That(Option<int>.None.MapOrElse(() => -1, x => x * 10)).IsEqualTo(-1);
    }
}
