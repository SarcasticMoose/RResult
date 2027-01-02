using RResults.Extensions.Functional.Options;
using RResults.Extensions.Functional.Results;
using RResults.Options;
using RResults.Results;

namespace RResults.Tests.ResultTests;

public class StateOverloadTests
{
    private static Result<int, TestBaseError> Ok(int value) => Result<int, TestBaseError>.Ok(value);
    private static Result<int, TestBaseError> Err(string message = "e") => Result<int, TestBaseError>.Error(new TestBaseError(message));

    [Test]
    public async Task Map_State_Ok() =>
        await Assert.That(Ok(2).Map(10, static (x, s) => x + s).Ok().UnwrapOrThrow()).IsEqualTo(12);

    [Test]
    public async Task Map_State_Err() =>
        await Assert.That(Err("boom").Map(10, static (x, s) => x + s).ExpectError("x").Message).IsEqualTo("boom");

    [Test]
    public async Task Map_State_Default_Throws() =>
        await Assert.That(() => default(Result<int, TestBaseError>).Map(10, static (x, s) => x + s))
            .Throws<InvalidOperationException>();

    [Test]
    public async Task MapError_State_Err() =>
        await Assert.That(Err("a").MapError(5, static (e, s) => new TestBaseError(e.Message + s)).ExpectError("x").Message)
            .IsEqualTo("a5");

    [Test]
    public async Task MapError_State_Ok() =>
        await Assert.That(Ok(1).MapError(5, static (e, s) => new TestBaseError(e.Message + s)).UnwrapOrThrow()).IsEqualTo(1);

    [Test]
    public async Task AndThen_State_Ok() =>
        await Assert.That(Ok(4).AndThen(2, static (x, s) => Result<int, TestBaseError>.Ok(x * s)).UnwrapOrThrow()).IsEqualTo(8);

    [Test]
    public async Task AndThen_State_Err() =>
        await Assert.That(Err().AndThen(2, static (x, s) => Result<int, TestBaseError>.Ok(x * s)).IsError).IsTrue();

    [Test]
    public async Task OrElse_State_Err_Recovers() =>
        await Assert.That(Err().OrElse(7, static (e, s) => Result<int, TestBaseError>.Ok(s)).UnwrapOrThrow()).IsEqualTo(7);

    [Test]
    public async Task OrElse_State_Ok_Passes() =>
        await Assert.That(Ok(1).OrElse(7, static (e, s) => Result<int, TestBaseError>.Ok(s)).UnwrapOrThrow()).IsEqualTo(1);

    [Test]
    public async Task MapOrElse_State_Ok() =>
        await Assert.That(Ok(3).MapOrElse(100, static (e, s) => s, static (x, s) => x + s)).IsEqualTo(103);

    [Test]
    public async Task MapOrElse_State_Err() =>
        await Assert.That(Err().MapOrElse(100, static (e, s) => s, static (x, s) => x + s)).IsEqualTo(100);

    [Test]
    public async Task UnwrapOrElse_State_Err() =>
        await Assert.That(Err().UnwrapOrElse(9, static (e, s) => s)).IsEqualTo(9);

    [Test]
    public async Task UnwrapOrElse_State_Ok() =>
        await Assert.That(Ok(1).UnwrapOrElse(9, static (e, s) => s)).IsEqualTo(1);

    [Test]
    public async Task UnwrapOrElse_State_Default_Throws() =>
        await Assert.That(() => default(Result<int, TestBaseError>).UnwrapOrElse(9, static (e, s) => s))
            .Throws<InvalidOperationException>();

    [Test]
    public async Task Match_State_Ok() =>
        await Assert.That(Ok(2).Match(10, static (x, s) => x * s, static (e, s) => -s)).IsEqualTo(20);

    [Test]
    public async Task Match_State_Err() =>
        await Assert.That(Err().Match(10, static (x, s) => x * s, static (e, s) => -s)).IsEqualTo(-10);

    [Test]
    public async Task Match_State_Default_Throws() =>
        await Assert.That(() => default(Result<int, TestBaseError>).Match(10, static (x, s) => x, static (e, s) => s))
            .Throws<InvalidOperationException>();

    [Test]
    public async Task IsOkAnd_State() =>
        await Assert.That(Ok(5).IsOkAnd(5, static (x, s) => x == s)).IsTrue();

    [Test]
    public async Task IsErrorAnd_State() =>
        await Assert.That(Err("bad").IsErrorAnd("bad", static (e, s) => e.Message == s)).IsTrue();

    [Test]
    public async Task Inspect_State_RunsOnOk_AndReturnsResult()
    {
        var seen = new int[1];

        var result = Ok(4).Inspect(seen, static (x, s) => s[0] = x);

        await Assert.That(seen[0]).IsEqualTo(4);
        await Assert.That(result.UnwrapOrThrow()).IsEqualTo(4);
    }

    [Test]
    public async Task InspectError_State_RunsOnErr_AndReturnsResult()
    {
        var seen = new string[1];

        var result = Err("z").InspectError(seen, static (e, s) => s[0] = e.Message);

        await Assert.That(seen[0]).IsEqualTo("z");
        await Assert.That(result.UnwrapErrorOrThrow().Message).IsEqualTo("z");
    }

    // ref struct state (ReadOnlySpan<char>): the span work runs in a sync helper.

    private static int SpanStateMap() =>
        Ok(1).Map("abc".AsSpan(), static (x, s) => x + s.Length).UnwrapOrThrow();

    private static int SpanStateMatch() =>
        Err().Match("abcd".AsSpan(), static (x, s) => x, static (e, s) => s.Length);

    [Test]
    public async Task Map_RefStructState_Span()
    {
        await Assert.That(SpanStateMap()).IsEqualTo(4);
    }

    [Test]
    public async Task Match_RefStructState_Span()
    {
        await Assert.That(SpanStateMatch()).IsEqualTo(4);
    }

    [Test]
    public async Task OptionMatch_State_Some() =>
        await Assert.That(Option<int>.Some(3).Match(10, static (x, s) => x + s, static s => -s)).IsEqualTo(13);

    [Test]
    public async Task OptionMatch_State_None() =>
        await Assert.That(Option<int>.None.Match(10, static (x, s) => x + s, static s => -s)).IsEqualTo(-10);
}
