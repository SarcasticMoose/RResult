using RResults.Extensions.Functional.Options;
using RResults.Options;

namespace RResults.Tests.OptionTests.Extensions;

// A span cannot live across an await, so each test reads the span before asserting.
public class AsSliceExtensionsTests
{
    [Test]
    public async Task AsSlice_OnNoneOption_ReturnsEmptySpan()
    {
        var option = Option<int>.None;
        var length = option.AsSlice().Length;

        await Assert.That(length).IsEqualTo(0);
    }

    [Test]
    public async Task AsSlice_OnSomeArrayOption_ReturnsSpanWithAllElements()
    {
        var option = Option<int[]>.Some([1, 2, 3, 4]);
        var items = option.AsSlice().ToArray();

        await Assert.That(items).IsSequenceEqualTo([1, 2, 3, 4]);
    }

    [Test]
    public async Task AsSlice_OnSomeSingleValueOption_ReturnsSpanWithOneElement()
    {
        var option = Option<int>.Some(1);
        var items = option.AsSlice().ToArray();

        await Assert.That(items).IsSequenceEqualTo([1]);
    }

    [Test]
    public async Task AsSlice_OnSomeStringOption_ReturnsSpanOfChars()
    {
        var option = Option<string>.Some("VALUE");
        var items = option.AsSlice().ToArray();

        await Assert.That(items).IsSequenceEqualTo(['V', 'A', 'L', 'U', 'E']);
    }
}
