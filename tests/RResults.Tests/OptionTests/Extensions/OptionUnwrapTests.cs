using RResults.Extensions.Functional.Options;
using RResults.Options;

namespace RResults.Tests.OptionTests.Extensions;

public class OptionUnwrapTests
{
    [Test]
    public async Task UnwrapOr_Some_ReturnsValue_None_ReturnsFallback()
    {
        await Assert.That(Option<int>.Some(1).UnwrapOr(9)).IsEqualTo(1);
        await Assert.That(Option<int>.None.UnwrapOr(9)).IsEqualTo(9);
    }

    [Test]
    public async Task UnwrapOrElse_Some_DoesNotCallFunction_None_CallsIt()
    {
        var called = false;
        await Assert.That(Option<int>.Some(1).UnwrapOrElse(() => { called = true; return 9; })).IsEqualTo(1);
        await Assert.That(called).IsFalse();

        await Assert.That(Option<int>.None.UnwrapOrElse(() => 9)).IsEqualTo(9);
    }

    [Test]
    public async Task UnwrapOrDefault_Some_ReturnsValue_None_ReturnsDefault()
    {
        await Assert.That(Option<int>.Some(7).UnwrapOrDefault()).IsEqualTo(7);
        await Assert.That(Option<int>.None.UnwrapOrDefault()).IsEqualTo(0);
        await Assert.That(Option<string>.None.UnwrapOrDefault()).IsNull();
    }
}
