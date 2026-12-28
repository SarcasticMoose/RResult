using RResults.Results;
using RResults.Results.Errors;

namespace RResults.Tests.ResultTests;

public class InterfaceTests
{
    private static TResult Parse<TResult>(string s)
        where TResult : IResult<TResult, int, TestBaseError>
        => int.TryParse(s, out var i) ? TResult.Ok(i) : TResult.Error(new TestBaseError(s));

    private static TResponse Reject<TResponse>(IError error)
        where TResponse : IErrorFactory<TResponse, IError>
        => TResponse.Error(error);

    private static int OkOrZero<TResult>(TResult result)
        where TResult : IResult<int, TestBaseError>
        => result.Ok().Match(v => v, () => 0);

    [Test]
    public async Task StaticFactory_CreatesOk()
    {
        var result = Parse<Result<int, TestBaseError>>("7");

        await Assert.That(result is Ok<int>(7)).IsTrue();
        await Assert.That(OkOrZero(result)).IsEqualTo(7);
    }

    [Test]
    public async Task StaticFactory_CreatesError()
    {
        var result = Parse<Result<int, TestBaseError>>("x");

        await Assert.That(result.IsError).IsTrue();
        await Assert.That(result.Error().UnwrapOrThrow().Message).IsEqualTo("x");
        await Assert.That(OkOrZero(result)).IsEqualTo(0);
    }

    [Test]
    public async Task ErrorFactory_CreatesErrorWithoutKnowingValueType()
    {
        var result = Reject<Result<string, IError>>(new TestBaseError("invalid"));

        await Assert.That(result is Err<IError>(TestBaseError { Message: "invalid" })).IsTrue();
    }

    [Test]
    public async Task ConstrainedGenericCalls_DoNotAllocate()
    {
        var (allocated, sum) = MeasureConstrainedCalls();

        await Assert.That(allocated).IsEqualTo(0L);
        await Assert.That(sum).IsGreaterThan(0);
    }

    // Kept synchronous so the async state machine cannot add allocations to the measurement.
    private static (long Allocated, int Sum) MeasureConstrainedCalls()
    {
        var sum = 0;
        for (var i = 0; i < 100; i++) sum += OkOrZero(Parse<Result<int, TestBaseError>>("1"));

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 10_000; i++) sum += OkOrZero(Parse<Result<int, TestBaseError>>("1"));
        return (GC.GetAllocatedBytesForCurrentThread() - before, sum);
    }
}
