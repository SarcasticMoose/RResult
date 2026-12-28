using RResults.Results;

namespace RResults.Tests.ResultTests;

public class UnionTests
{
    private static Result<int, TestBaseError> Parse(string s) =>
        int.TryParse(s, out var i) ? new Ok<int>(i) : new Err<TestBaseError>(new TestBaseError(s));

    private static string Describe(Result<int, TestBaseError> result) => result switch
    {
        Ok<int>(var value) => $"ok {value}",
        Err<TestBaseError>(var error) => $"err {error.Message}",
    };

    [Test]
    public async Task Switch_OnOk_MatchesOkCase()
    {
        await Assert.That(Describe(Parse("42"))).IsEqualTo("ok 42");
    }

    [Test]
    public async Task Switch_OnErr_MatchesErrCase()
    {
        await Assert.That(Describe(Parse("x"))).IsEqualTo("err x");
    }

    [Test]
    public async Task Factories_ProduceSameCasesAsImplicitConversions()
    {
        await Assert.That(Result<int, TestBaseError>.Ok(1) is Ok<int>(1)).IsTrue();
        await Assert.That(Result<int, TestBaseError>.Error(new TestBaseError()) is Err<TestBaseError>).IsTrue();
    }

    [Test]
    public async Task SameTypeForValueAndError_IsUnambiguous()
    {
        Result<TestBaseError, TestBaseError> result = new Err<TestBaseError>(new TestBaseError("e"));

        await Assert.That(result.IsError).IsTrue();
        await Assert.That(result is Ok<TestBaseError>).IsFalse();
    }

    [Test]
    public async Task Default_IsNeitherOkNorError()
    {
        var result = default(Result<int, TestBaseError>);

        await Assert.That(result.HasValue).IsFalse();
        await Assert.That(result.IsOk).IsFalse();
        await Assert.That(result.IsError).IsFalse();
        // Reads the union-contract property on purpose to check that default has no case.
#pragma warning disable RR0001
        await Assert.That(result.Value).IsNull();
#pragma warning restore RR0001
        await Assert.That(() => result.Match(ok => ok, _ => 0)).Throws<InvalidOperationException>();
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
        var ok = Parse("42");
        var err = Parse("x");
        var sum = 0;
        for (var i = 0; i < 100; i++)
        {
            if (ok is Ok<int>(var v)) sum += v;
            if (err is Err<TestBaseError>) sum++;
        }

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 10_000; i++)
        {
            if (ok is Ok<int>(var v)) sum += v;
            if (err is Err<TestBaseError>) sum++;
        }

        return (GC.GetAllocatedBytesForCurrentThread() - before, sum);
    }
}
