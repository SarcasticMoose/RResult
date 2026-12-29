using RResults.Options;

namespace RResults.Tests.OptionTests;

public class UnionTests
{
    private static string Describe(Option<int> option) => option switch
    {
        Some<int>(var value) => $"some {value}",
        None => "none",
    };

    [Test]
    public async Task Switch_OnSome_MatchesSomeCase()
    {
        Option<int> option = new Some<int>(5);
        await Assert.That(Describe(option)).IsEqualTo("some 5");
    }

    [Test]
    public async Task Switch_OnNone_MatchesNoneCase()
    {
        Option<int> option = new None();
        await Assert.That(Describe(option)).IsEqualTo("none");
        await Assert.That(Describe(Option<int>.None)).IsEqualTo("none");
        await Assert.That(Describe(default)).IsEqualTo("none");
    }

    [Test]
    public async Task SomeWithNull_IsNone()
    {
        Option<string?> option = new Some<string?>(null);
        await Assert.That(option.IsNone).IsTrue();
        await Assert.That(option is None).IsTrue();
    }

    [Test]
    public async Task NullableValueType_NullIsNone_ValueIsSome()
    {
        Option<int?> none = new Some<int?>(null);
        Option<int?> some = new Some<int?>(0);

        await Assert.That(none.IsNone).IsTrue();
        await Assert.That(some.IsSome).IsTrue();
        await Assert.That(some is Some<int?>(0)).IsTrue();
    }

    [Test]
    public async Task PatternMatching_DoesNotAllocate()
    {
        var (allocated, sum) = MeasurePatternMatching();

        await Assert.That(allocated).IsEqualTo(0L);
        await Assert.That(sum).IsGreaterThan(0);
    }

    // Kept synchronous so the async state machine cannot add allocations to the measurement.
    private static (long Allocated, int Sum) MeasurePatternMatching()
    {
        Option<int> some = new Some<int>(3);
        Option<int> none = new None();
        var sum = 0;
        for (var i = 0; i < 100; i++)
        {
            if (some is Some<int>(var v)) sum += v;
            if (none is None) sum++;
        }

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 10_000; i++)
        {
            if (some is Some<int>(var v)) sum += v;
            if (none is None) sum++;
        }

        return (GC.GetAllocatedBytesForCurrentThread() - before, sum);
    }
}
