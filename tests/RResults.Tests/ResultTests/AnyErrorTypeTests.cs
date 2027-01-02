using RResults.Extensions.Functional.Options;
using RResults.Extensions.Functional.Results;
using RResults.Options;
using RResults.Results;

namespace RResults.Tests.ResultTests;

public enum ParseError
{
    Empty,
    NotANumber
}

public class AnyErrorTypeTests
{
    private static Result<int, ParseError> Parse(string s)
    {
        if (s.Length == 0) return Result<int, ParseError>.Error(ParseError.Empty);
        return int.TryParse(s, out var n)
            ? Result<int, ParseError>.Ok(n)
            : Result<int, ParseError>.Error(ParseError.NotANumber);
    }

    [Test]
    public async Task IntError_OkErrorAndMatch()
    {
        var ok = Result<string, int>.Ok("fine");
        var err = Result<string, int>.Error(404);

        await Assert.That(ok.Match(v => v, code => $"code {code}")).IsEqualTo("fine");
        await Assert.That(err.Match(v => v, code => $"code {code}")).IsEqualTo("code 404");
        await Assert.That(err.UnwrapErrorOrThrow()).IsEqualTo(404);
    }

    [Test]
    public async Task StringError_MapAndMapError()
    {
        var ok = Result<int, string>.Ok(2).Map(x => x * 10);
        var err = Result<int, string>.Error("bad").MapError(e => e.Length);

        await Assert.That(ok.UnwrapOrThrow()).IsEqualTo(20);
        await Assert.That(err.UnwrapErrorOrThrow()).IsEqualTo(3);
    }

    [Test]
    public async Task EnumError_FromFunction()
    {
        await Assert.That(Parse("42").UnwrapOrThrow()).IsEqualTo(42);
        await Assert.That(Parse("").UnwrapErrorOrThrow()).IsEqualTo(ParseError.Empty);
        await Assert.That(Parse("x").UnwrapErrorOrThrow()).IsEqualTo(ParseError.NotANumber);
    }

    [Test]
    public async Task UnwrapOrThrow_MessageUsesErrorToString()
    {
        await Assert.That(() => Parse("x").UnwrapOrThrow())
            .Throws<InvalidOperationException>()
            .WithMessageContaining("NotANumber");
        await Assert.That(() => Result<int, int>.Error(7).Expect("failed"))
            .Throws<InvalidOperationException>()
            .WithMessage("failed: 7");
    }

    [Test]
    public async Task Option_OkOr()
    {
        await Assert.That(Option<int>.Some(1).OkOr("missing").UnwrapOrThrow()).IsEqualTo(1);
        await Assert.That(Option<int>.None.OkOr("missing").UnwrapErrorOrThrow()).IsEqualTo("missing");
    }

    [Test]
    public async Task Option_OkOrElse_IsLazy()
    {
        var called = false;
        var ok = Option<int>.Some(1).OkOrElse(() => { called = true; return 0; });

        await Assert.That(ok.UnwrapOrThrow()).IsEqualTo(1);
        await Assert.That(called).IsFalse();
        await Assert.That(Option<int>.None.OkOrElse(() => -1).UnwrapErrorOrThrow()).IsEqualTo(-1);
    }
}
