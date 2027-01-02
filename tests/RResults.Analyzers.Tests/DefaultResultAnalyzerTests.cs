namespace RResults.Analyzers.Tests;

public class DefaultResultAnalyzerTests
{
    [Test]
    public async Task DefaultExpression_IsFlagged() => await Verify<DefaultResultAnalyzer>.Flagged(
        "static Result<int, string> M() => default(Result<int, string>);",
        "'Result<int, string>'");

    [Test]
    public async Task DefaultLiteral_IsFlagged() => await Verify<DefaultResultAnalyzer>.Flagged(
        "static Result<int, string> M() { Result<int, string> res = default; return res; }");

    [Test]
    public async Task ParameterlessConstructor_IsFlagged() => await Verify<DefaultResultAnalyzer>.Flagged(
        "static Result<int, string> M() => new Result<int, string>();");

    [Test]
    public async Task DefaultParameterValue_IsFlagged() => await Verify<DefaultResultAnalyzer>.Flagged(
        "static bool M(Result<int, string> res = default) => res.IsOk;");

    [Test]
    public async Task Factories_AreNotFlagged() => await Verify<DefaultResultAnalyzer>.Clean("""
        static Result<int, string>[] M() =>
        [
            Result<int, string>.Ok(1),
            Result<int, string>.Error("e"),
            new Result<int, string>(new Ok<int>(1)),
            new Ok<int>(2),
            new Err<string>("e"),
        ];
        """);

    [Test]
    public async Task DefaultOption_IsNotFlagged() => await Verify<DefaultResultAnalyzer>.Clean(
        "static Option<int> M() => default;");

    [Test]
    public async Task DefaultOfTypeParameter_IsNotFlagged() => await Verify<DefaultResultAnalyzer>.Clean(
        "static T? M<T>() => default;");
}
