using RResults.Options;

namespace RResults.Tests.OptionTests.Extensions;

public class MatchTests
{
    [Test]
    public async Task Match_OnSomeOption_ReturnsSomePredicate()
    {
        var option = Option<int>.Some(42);
        string value = option.Match(
            ok => ok.ToString(),
            () => "Nothing");

        await Assert.That(value).IsEqualTo("42");
    }

    [Test]
    public async Task Match_OnNoneOption_ReturnsNonePredicate()
    {
        var option = Option<int>.None;
        var value = option.Match(
            ok => ok.ToString(),
            () => "Nothing");

        await Assert.That(value).IsEqualTo("Nothing");
    }
}
