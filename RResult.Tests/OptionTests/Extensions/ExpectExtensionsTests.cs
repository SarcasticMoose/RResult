using RResult.Extensions.Functional.Option;
using RResult.Options;

namespace RResult.Tests.OptionTests.Extensions;

public class OptionExpectTests
{
    [Test]
    public async Task Expect_OnSomeOption_ReturnsValue()
    {
        var option = Option<int>.Some(42);
        int value = option.Expect("Should not throw");

        await Assert.That(value).IsEqualTo(42);
        await Assert.That(option.IsSome).IsTrue();
    }

    [Test]
    public async Task Expect_OnNoneOption_ThrowsInvalidOperationException()
    {
        var option = Option<int>.None;

        await Assert.That(() => option.Expect("Custom error message"))
            .Throws<InvalidOperationException>()
            .WithMessage("Custom error message");
        await Assert.That(option.IsNone).IsTrue();
    }
}
