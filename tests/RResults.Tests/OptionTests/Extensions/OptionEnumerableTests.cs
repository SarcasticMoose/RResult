using RResults.Extensions.Functional.Options;
using RResults.Options;

namespace RResults.Tests.OptionTests.Extensions;

public class OptionEnumerableTests
{
    [Test]
    public async Task AsEnumerable_Some_YieldsOneValue()
    {
        var items = Option<int>.Some(3).AsEnumerable().ToList();
        await Assert.That(items).IsEquivalentTo([3]);
    }

    [Test]
    public async Task AsEnumerable_None_YieldsNothing()
    {
        var items = Option<int>.None.AsEnumerable().ToList();
        await Assert.That(items).IsEmpty();
    }

    [Test]
    public async Task AsEnumerable_Some_ForeachAndLinqWork()
    {
        var seen = new List<int>();
        foreach (var value in Option<int>.Some(4).AsEnumerable()) seen.Add(value);

        await Assert.That(seen).IsEquivalentTo([4]);
        await Assert.That(Option<int>.Some(4).AsEnumerable().Sum()).IsEqualTo(4);
    }
}
