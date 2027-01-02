namespace RResults.Analyzers.Tests;

public class MapReturningResultAnalyzerTests
{
    private const string Parse = "static Result<int, string> Parse(string s) => Result<int, string>.Ok(s.Length);\n";

    [Test]
    public async Task MapReturningResult_IsFlagged() => await Verify<MapReturningResultAnalyzer>.Flagged(
        Parse + "static Result<Result<int, string>, string> M(Result<string, string> res) => res.Map(Parse);",
        "use 'AndThen'");

    [Test]
    public async Task MapThenFlatten_IsFlagged() => await Verify<MapReturningResultAnalyzer>.Flagged(
        Parse + "static Result<int, string> M(Result<string, string> res) => res.Map(s => Parse(s)).Flatten();");

    [Test]
    public async Task MapAsyncReturningResult_IsFlagged() => await Verify<MapReturningResultAnalyzer>.Flagged(
        Parse + "static ValueTask<Result<Result<int, string>, string>> M(Task<Result<string, string>> task) => task.MapAsync(Parse);",
        "use 'AndThenAsync'");

    [Test]
    public async Task MapAsyncOnResult_IsFlagged() => await Verify<MapReturningResultAnalyzer>.Flagged(
        Parse + "static ValueTask<Result<Result<int, string>, string>> M(Result<string, string> res) => res.MapAsync(s => Task.FromResult(Parse(s)));",
        "use 'AndThenAsync'");

    [Test]
    public async Task MapToValue_IsNotFlagged() => await Verify<MapReturningResultAnalyzer>.Clean(
        "static Result<int, string> M(Result<string, string> res) => res.Map(s => s.Length);");

    [Test]
    public async Task MapToResultWithOtherError_IsNotFlagged() => await Verify<MapReturningResultAnalyzer>.Clean(
        "static Result<Result<int, int>, string> M(Result<string, string> res) => res.Map(s => Result<int, int>.Ok(s.Length));");

    [Test]
    public async Task AndThen_IsNotFlagged() => await Verify<MapReturningResultAnalyzer>.Clean(
        Parse + "static Result<int, string> M(Result<string, string> res) => res.AndThen(Parse);");
}
