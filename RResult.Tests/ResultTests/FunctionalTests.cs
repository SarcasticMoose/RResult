using RResult.Extensions.Functional.Results;
using RResult.Options;
using RResult.Results;

namespace RResult.Tests.ResultTests;

public class FunctionalTests
{
    private static Result<int, TestBaseError> Ok(int value) => Result<int, TestBaseError>.Ok(value);
    private static Result<int, TestBaseError> Err(string message = "e") => Result<int, TestBaseError>.Error(new TestBaseError(message));

    private static Result<int, TestBaseError> Parse(string s) =>
        int.TryParse(s, out var i) ? Ok(i) : Err(s);

    // Ok() / Error()

    [Test]
    public async Task Ok_ReturnsSomeOnSuccess_NoneOnError()
    {
        await Assert.That(Ok(1).Ok().UnwrapOrThrow()).IsEqualTo(1);
        await Assert.That(Err().Ok().IsNone).IsTrue();
        await Assert.That(default(Result<int, TestBaseError>).Ok().IsNone).IsTrue();
    }

    [Test]
    public async Task Error_ReturnsSomeOnError_NoneOnSuccess()
    {
        await Assert.That(Err("x").Error().UnwrapOrThrow().Message).IsEqualTo("x");
        await Assert.That(Ok(1).Error().IsNone).IsTrue();
    }

    // Map family

    [Test]
    public async Task Map_TransformsValue_AndPassesErrorThrough()
    {
        await Assert.That(Ok(2).Map(x => x * 2).UnwrapOrThrow()).IsEqualTo(4);
        await Assert.That(Err("e").Map(x => x * 2).UnwrapErrorOrThrow().Message).IsEqualTo("e");
    }

    [Test]
    public async Task Map_DoesNotCallFunctionOnError()
    {
        var called = false;
        Err().Map(x => { called = true; return x; });
        await Assert.That(called).IsFalse();
    }

    [Test]
    public async Task MapOr_And_MapOrElse()
    {
        await Assert.That(Ok(2).MapOr("none", x => x.ToString())).IsEqualTo("2");
        await Assert.That(Err().MapOr("none", x => x.ToString())).IsEqualTo("none");
        await Assert.That(Ok(2).MapOrElse(e => e.Message, x => x.ToString())).IsEqualTo("2");
        await Assert.That(Err("boom").MapOrElse(e => e.Message, x => x.ToString())).IsEqualTo("boom");
    }

    [Test]
    public async Task MapError_OnSuccess_KeepsValue()
    {
        await Assert.That(Ok(1).MapError(e => new NewTypeError(e.Message)).UnwrapOrThrow()).IsEqualTo(1);
    }

    // Chaining

    [Test]
    public async Task AndThen_ChainsOnSuccess_AndShortCircuitsOnError()
    {
        await Assert.That(Parse("42").AndThen(x => Ok(x + 1)).UnwrapOrThrow()).IsEqualTo(43);
        await Assert.That(Parse("x").AndThen(x => Ok(x + 1)).UnwrapErrorOrThrow().Message).IsEqualTo("x");
        await Assert.That(Parse("1").AndThen(_ => Err("second")).UnwrapErrorOrThrow().Message).IsEqualTo("second");
    }

    [Test]
    public async Task And_ReturnsOtherOnSuccess()
    {
        await Assert.That(Ok(1).And(Ok(2)).UnwrapOrThrow()).IsEqualTo(2);
        await Assert.That(Err("first").And(Ok(2)).UnwrapErrorOrThrow().Message).IsEqualTo("first");
    }

    [Test]
    public async Task OrElse_RecoversFromError()
    {
        await Assert.That(Err().OrElse(_ => Result<int, NewTypeError>.Ok(0)).UnwrapOrThrow()).IsEqualTo(0);
        await Assert.That(Ok(5).OrElse(_ => Result<int, NewTypeError>.Ok(0)).UnwrapOrThrow()).IsEqualTo(5);
    }

    [Test]
    public async Task Or_ReturnsOtherOnError()
    {
        await Assert.That(Err().Or(Ok(9)).UnwrapOrThrow()).IsEqualTo(9);
        await Assert.That(Ok(1).Or(Ok(9)).UnwrapOrThrow()).IsEqualTo(1);
    }

    [Test]
    public async Task Flatten_RemovesNesting()
    {
        var nestedOk = Result<Result<int, TestBaseError>, TestBaseError>.Ok(Ok(3));
        var nestedInnerErr = Result<Result<int, TestBaseError>, TestBaseError>.Ok(Err("inner"));
        var nestedOuterErr = Result<Result<int, TestBaseError>, TestBaseError>.Error(new TestBaseError("outer"));

        await Assert.That(nestedOk.Flatten().UnwrapOrThrow()).IsEqualTo(3);
        await Assert.That(nestedInnerErr.Flatten().UnwrapErrorOrThrow().Message).IsEqualTo("inner");
        await Assert.That(nestedOuterErr.Flatten().UnwrapErrorOrThrow().Message).IsEqualTo("outer");
    }

    // Unwrap family

    [Test]
    public async Task UnwrapOrThrow_And_Expect_ThrowOnError()
    {
        await Assert.That(() => Err("boom").UnwrapOrThrow())
            .Throws<InvalidOperationException>()
            .WithMessageContaining("boom");
        await Assert.That(() => Err("boom").Expect("parsing failed"))
            .Throws<InvalidOperationException>()
            .WithMessage("parsing failed: boom");
        await Assert.That(Ok(1).Expect("unused")).IsEqualTo(1);
    }

    [Test]
    public async Task UnwrapErrorOrThrow_And_ExpectError_ThrowOnSuccess()
    {
        await Assert.That(() => Ok(1).UnwrapErrorOrThrow()).Throws<InvalidOperationException>();
        await Assert.That(() => Ok(1).ExpectError("should fail"))
            .Throws<InvalidOperationException>()
            .WithMessage("should fail: 1");
        await Assert.That(Err("e").ExpectError("unused").Message).IsEqualTo("e");
    }

    [Test]
    public async Task UnwrapOr_UnwrapOrElse_UnwrapOrDefault()
    {
        await Assert.That(Ok(1).UnwrapOr(0)).IsEqualTo(1);
        await Assert.That(Err().UnwrapOr(0)).IsEqualTo(0);
        await Assert.That(Err("abcd").UnwrapOrElse(e => e.Message.Length)).IsEqualTo(4);
        await Assert.That(Err().UnwrapOrDefault()).IsEqualTo(0);
        await Assert.That(Result<string, TestBaseError>.Error(new TestBaseError()).UnwrapOrDefault()).IsNull();
    }

    [Test]
    public async Task DefaultResult_Throws()
    {
        var result = default(Result<int, TestBaseError>);

        await Assert.That(() => result.Map(x => x)).Throws<InvalidOperationException>();
        await Assert.That(() => result.AndThen(Ok)).Throws<InvalidOperationException>();
        await Assert.That(() => result.UnwrapOr(0)).Throws<InvalidOperationException>();
    }

    // Queries and inspection

    [Test]
    public async Task IsOkAnd_IsErrorAnd()
    {
        await Assert.That(Ok(2).IsOkAnd(x => x > 1)).IsTrue();
        await Assert.That(Ok(0).IsOkAnd(x => x > 1)).IsFalse();
        await Assert.That(Err().IsOkAnd(_ => true)).IsFalse();
        await Assert.That(Err("x").IsErrorAnd(e => e.Message == "x")).IsTrue();
        await Assert.That(Ok(1).IsErrorAnd(_ => true)).IsFalse();
    }

    [Test]
    public async Task Inspect_And_InspectError_RunOnlyForTheirCase()
    {
        var seen = new List<string>();

        Ok(1).Inspect(x => seen.Add($"ok {x}")).InspectError(e => seen.Add($"err {e.Message}"));
        Err("x").Inspect(x => seen.Add($"ok {x}")).InspectError(e => seen.Add($"err {e.Message}"));

        await Assert.That(seen).IsSequenceEqualTo(["ok 1", "err x"]);
    }

    // Conversions

    [Test]
    public async Task Transpose_ResultOfOption()
    {
        var okSome = Result<Option<int>, TestBaseError>.Ok(Option<int>.Some(1));
        var okNone = Result<Option<int>, TestBaseError>.Ok(Option<int>.None);
        var err = Result<Option<int>, TestBaseError>.Error(new TestBaseError("e"));

        await Assert.That(okSome.Transpose().UnwrapOrThrow().UnwrapOrThrow()).IsEqualTo(1);
        await Assert.That(okNone.Transpose().IsNone).IsTrue();
        await Assert.That(err.Transpose().UnwrapOrThrow().IsError).IsTrue();
    }

    [Test]
    public async Task Transpose_OptionOfResult()
    {
        await Assert.That(Option<Result<int, TestBaseError>>.Some(Ok(1)).Transpose().UnwrapOrThrow().UnwrapOrThrow()).IsEqualTo(1);
        await Assert.That(Option<Result<int, TestBaseError>>.None.Transpose().UnwrapOrThrow().IsNone).IsTrue();
        await Assert.That(Option<Result<int, TestBaseError>>.Some(Err()).Transpose().IsError).IsTrue();
    }

    [Test]
    public async Task AsEnumerable_YieldsValueOnlyOnSuccess()
    {
        await Assert.That(Ok(1).AsEnumerable()).IsSequenceEqualTo([1]);
        await Assert.That(Err().AsEnumerable()).IsEmpty();
    }

    // Collections

    [Test]
    public async Task Sequence_CollectsValues_OrReturnsFirstError()
    {
        await Assert.That(new[] { Ok(1), Ok(2), Ok(3) }.Sequence().UnwrapOrThrow()).IsSequenceEqualTo([1, 2, 3]);
        await Assert.That(new[] { Ok(1), Err("first"), Err("second") }.Sequence().UnwrapErrorOrThrow().Message).IsEqualTo("first");
        await Assert.That(Array.Empty<Result<int, TestBaseError>>().Sequence().UnwrapOrThrow()).IsEmpty();
    }

    [Test]
    public async Task Traverse_StopsAtFirstError()
    {
        var processed = new List<string>();

        var result = new[] { "1", "x", "3" }.Traverse(s => { processed.Add(s); return Parse(s); });

        await Assert.That(result.IsError).IsTrue();
        await Assert.That(processed).IsSequenceEqualTo(["1", "x"]);
    }

    // LINQ

    [Test]
    public async Task QuerySyntax_CombinesResults()
    {
        var sum = from a in Parse("1")
                  from b in Parse("2")
                  select a + b;

        var failed = from a in Parse("1")
                     from b in Parse("oops")
                     select a + b;

        await Assert.That(sum.UnwrapOrThrow()).IsEqualTo(3);
        await Assert.That(failed.UnwrapErrorOrThrow().Message).IsEqualTo("oops");
    }

    // Try

    [Test]
    public async Task Try_CatchesExceptionAsError()
    {
        var ok = Result.Try(() => int.Parse("5"), ex => new TestBaseError(ex.GetType().Name));
        var err = Result.Try(() => int.Parse("x"), ex => new TestBaseError(ex.GetType().Name));

        await Assert.That(ok.UnwrapOrThrow()).IsEqualTo(5);
        await Assert.That(err.UnwrapErrorOrThrow().Message).IsEqualTo(nameof(FormatException));
    }

    [Test]
    public async Task Try_RethrowsCancellation()
    {
        await Assert.That(() => Result.Try<int, TestBaseError>(() => throw new OperationCanceledException(), _ => new TestBaseError()))
            .Throws<OperationCanceledException>();
    }
}
