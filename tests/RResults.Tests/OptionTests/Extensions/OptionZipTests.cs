using RResults.Extensions.Functional.Options;
using RResults.Options;

namespace RResults.Tests.OptionTests.Extensions;

public class OptionZipTests
{
    [Test]
    public async Task Zip_BothSome_ReturnsTuple_OtherwiseNone()
    {
        await Assert.That(Option<int>.Some(1).Zip(Option<string>.Some("a")).UnwrapOrThrow()).IsEqualTo((1, "a"));
        await Assert.That(Option<int>.Some(1).Zip(Option<string>.None).IsNone).IsTrue();
        await Assert.That(Option<int>.None.Zip(Option<string>.Some("a")).IsNone).IsTrue();
        await Assert.That(Option<int>.None.Zip(Option<string>.None).IsNone).IsTrue();
    }

    [Test]
    public async Task ZipWith_BothSome_CombinesValues_OtherwiseNone()
    {
        await Assert.That(Option<int>.Some(2).ZipWith(Option<int>.Some(3), (a, b) => a * b).UnwrapOrThrow()).IsEqualTo(6);
        await Assert.That(Option<int>.Some(2).ZipWith(Option<int>.None, (a, b) => a * b).IsNone).IsTrue();
        await Assert.That(Option<int>.None.ZipWith(Option<int>.Some(3), (a, b) => a * b).IsNone).IsTrue();
    }

    [Test]
    public async Task Unzip_Some_SplitsTuple_None_GivesNoneNone()
    {
        var (first, second) = Option<(int, string)>.Some((1, "a")).Unzip();
        await Assert.That(first.UnwrapOrThrow()).IsEqualTo(1);
        await Assert.That(second.UnwrapOrThrow()).IsEqualTo("a");

        var (noneFirst, noneSecond) = Option<(int, string)>.None.Unzip();
        await Assert.That(noneFirst.IsNone).IsTrue();
        await Assert.That(noneSecond.IsNone).IsTrue();
    }
}
