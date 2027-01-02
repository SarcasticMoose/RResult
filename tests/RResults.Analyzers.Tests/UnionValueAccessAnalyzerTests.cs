namespace RResults.Analyzers.Tests;

public class UnionValueAccessAnalyzerTests
{
    private static async Task AssertFlagged(string body, string expectedType)
    {
        var diagnostics = await AnalyzerRunner.RunAsync<UnionValueAccessAnalyzer>(body);
        await Assert.That(diagnostics.Length).IsEqualTo(1);
        await Assert.That(diagnostics[0].Id).IsEqualTo(UnionValueAccessAnalyzer.DiagnosticId);
        await Assert.That(diagnostics[0].GetMessage()).Contains($"'{expectedType}.Value'");
    }

    private static async Task AssertClean(string body)
    {
        var diagnostics = await AnalyzerRunner.RunAsync<UnionValueAccessAnalyzer>(body);
        await Assert.That(diagnostics.Length).IsEqualTo(0);
    }

    [Test]
    public async Task OptionValue_IsFlagged() => await AssertFlagged(
        "static object M(Option<int> opt) => opt.Value;",
        "Option<int>");

    [Test]
    public async Task ResultValue_IsFlagged() => await AssertFlagged(
        "static object? M(Result<int, string> res) => res.Value;",
        "Result<int, string>");

    [Test]
    public async Task ValueOnUnwrappedResult_IsFlagged() => await AssertFlagged(
        "static object M(Result<Option<int>, string> res) => res.UnwrapOrThrow().Value;",
        "Option<int>");

    [Test]
    public async Task UnwrapOrThrow_IsNotFlagged() => await AssertClean(
        "static int M(Option<int> opt) => opt.UnwrapOrThrow();");

    [Test]
    public async Task IsPattern_IsNotFlagged() => await AssertClean(
        "static int M(Option<int> opt) => opt is Some<int> s ? s.Value : 0;");

    [Test]
    public async Task SwitchExpressionOverOption_IsNotFlagged() => await AssertClean("""
        static string M(Option<int> opt) => opt switch
        {
            Some<int>(var value) => value.ToString(),
            None => "none",
        };
        """);

    [Test]
    public async Task SwitchStatementOverResult_IsNotFlagged() => await AssertClean("""
        static int M(Result<int, string> res)
        {
            switch (res)
            {
                case Ok<int> ok: return ok.Value;
                case Err<string> err: return err.Error.Length;
                default: return 0;
            }
        }
        """);

    [Test]
    public async Task TryGetValue_IsNotFlagged() => await AssertClean("""
        static int M(Option<int> opt, Result<int, string> res)
        {
            var a = opt.TryGetValue(out Some<int> some) ? some.Value : 0;
            var b = res.TryGetValue(out Ok<int> ok) ? ok.Value : 0;
            return a + b;
        }
        """);

    [Test]
    public async Task ValueOnUnrelatedTypes_IsNotFlagged() => await AssertClean("""
        static int M(Some<int> some, Ok<int> ok, int? nullable) => some.Value + ok.Value + nullable!.Value;
        """);
}
