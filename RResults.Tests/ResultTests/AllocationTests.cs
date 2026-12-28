using RResults.Extensions.Functional.Results;
using RResults.Extensions.Functional.Results.Async;
using RResults.Options;
using RResults.Results;

namespace RResults.Tests.ResultTests;

/// <summary>
/// Guards the "no garbage" promise: the hot paths of <see cref="Result{T, TError}"/> must not
/// allocate on the managed heap. Each check warms the code up first (JIT, static delegate caches),
/// then counts bytes allocated by the current thread over many calls.
/// </summary>
public class AllocationTests
{
    private const int Iterations = 1_000;

    private static readonly TestBaseError SharedError = new("boom");
    private static readonly Result<int, TestBaseError> OkResult = Result<int, TestBaseError>.Ok(42);
    private static readonly Result<int, TestBaseError> ErrResult = Result<int, TestBaseError>.Error(SharedError);

    // Results are written here so the JIT cannot drop the work.
    private static int _sink;
    private static object? _objectSink;

    private static long AllocatedBy(Action action)
    {
        action();
        action();

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < Iterations; i++)
            action();
        return GC.GetAllocatedBytesForCurrentThread() - before;
    }

    private static async Task AssertNoAllocations(Action action) =>
        await Assert.That(AllocatedBy(action)).IsEqualTo(0L);

    public static IEnumerable<Func<Result<int, TestBaseError>>> BothCases()
    {
        yield return () => OkResult;
        yield return () => ErrResult;
    }

    [Test]
    public async Task Create_Ok() =>
        await AssertNoAllocations(static () => _sink += Result<int, TestBaseError>.Ok(_sink).IsOk ? 1 : 0);

    [Test]
    public async Task Create_Error() =>
        await AssertNoAllocations(static () => _sink += Result<int, TestBaseError>.Error(SharedError).IsError ? 1 : 0);

    [Test]
    public async Task Create_FromCaseTypes()
    {
        await AssertNoAllocations(static () =>
        {
            Result<int, TestBaseError> ok = new Ok<int>(_sink);
            Result<int, TestBaseError> err = new Err<TestBaseError>(SharedError);
            _sink += (ok.IsOk ? 1 : 0) + (err.IsError ? 1 : 0);
        });
    }

    [Test]
    [MethodDataSource(nameof(BothCases))]
    public async Task Match(Result<int, TestBaseError> r)
    {
        await AssertNoAllocations(() => _sink += r.Match(static v => v, static _ => -1));
    }

    [Test]
    [MethodDataSource(nameof(BothCases))]
    public async Task Match_WithState(Result<int, TestBaseError> r)
    {
        await AssertNoAllocations(() => _sink += r.Match(7, static (v, s) => v + s, static (_, s) => -s));
    }

    [Test]
    [MethodDataSource(nameof(BothCases))]
    public async Task SwitchPattern(Result<int, TestBaseError> r)
    {
        await AssertNoAllocations(() => _sink += r switch
        {
            Ok<int>(var v) => v,
            Err<TestBaseError> => -1,
        });
    }

    [Test]
    [MethodDataSource(nameof(BothCases))]
    public async Task TryGetValue(Result<int, TestBaseError> r)
    {
        await AssertNoAllocations(() =>
        {
            if (r.TryGetValue(out Ok<int> ok)) _sink += ok.Value;
            if (r.TryGetValue(out Err<TestBaseError> err)) _objectSink = err.Error;
        });
    }

    [Test]
    [MethodDataSource(nameof(BothCases))]
    public async Task ToOption(Result<int, TestBaseError> r)
    {
        await AssertNoAllocations(() =>
        {
            Option<int> value = r.Ok();
            Option<TestBaseError> error = r.Error();
            _sink += (value.IsSome ? 1 : 0) + (error.IsSome ? 1 : 0);
        });
    }

    [Test]
    [MethodDataSource(nameof(BothCases))]
    public async Task Pipeline_StaticLambdas(Result<int, TestBaseError> r)
    {
        await AssertNoAllocations(() => _sink += r
            .Map(static x => x * 2)
            .AndThen(static x => x < 1_000 ? Result<int, TestBaseError>.Ok(x) : Result<int, TestBaseError>.Error(SharedError))
            .MapError(static e => e)
            .Inspect(static x => _sink ^= x)
            .Map(static x => x + 1)
            .UnwrapOr(-1));
    }

    [Test]
    [MethodDataSource(nameof(BothCases))]
    public async Task Pipeline_StateOverloads(Result<int, TestBaseError> r)
    {
        await AssertNoAllocations(() =>
        {
            var factor = _sink & 7;
            _sink += r
                .Map(factor, static (x, f) => x * f)
                .AndThen(factor, static (x, f) => Result<int, TestBaseError>.Ok(x + f))
                .UnwrapOrElse(factor, static (_, f) => -f);
        });
    }

    [Test]
    [MethodDataSource(nameof(BothCases))]
    public async Task Linq_QuerySyntax(Result<int, TestBaseError> r)
    {
        await AssertNoAllocations(() =>
        {
            var q = from a in r
                    select a + 1;
            _sink += q.UnwrapOr(0);
        });
    }

    [Test]
    [MethodDataSource(nameof(BothCases))]
    public async Task MapAsync_CompletedSynchronously(Result<int, TestBaseError> r)
    {
        await AssertNoAllocations(() =>
        {
            var task = r.MapAsync(static x => new ValueTask<int>(x + 1));
            _sink += task.IsCompletedSuccessfully ? task.Result.UnwrapOr(0) : 0;
        });
    }

    [Test]
    [MethodDataSource(nameof(BothCases))]
    public async Task AndThenAsync_CompletedSynchronously(Result<int, TestBaseError> r)
    {
        await AssertNoAllocations(() =>
        {
            var task = r.AndThenAsync(static x => new ValueTask<Result<int, TestBaseError>>(Result<int, TestBaseError>.Ok(x + 1)));
            _sink += task.IsCompletedSuccessfully ? task.Result.UnwrapOr(0) : 0;
        });
    }

    /// <summary>
    /// <c>Value</c> exists for the union runtime and boxes by design (analyzer RR0001 warns about it).
    /// This documents the cost so a change in behaviour is noticed.
    /// </summary>
    [Test]
    public async Task Value_Boxes()
    {
        var r = OkResult;
#pragma warning disable RR0001
        var allocated = AllocatedBy(() => _objectSink = r.Value);
#pragma warning restore RR0001
        await Assert.That(allocated).IsGreaterThan(0L);
    }
}
