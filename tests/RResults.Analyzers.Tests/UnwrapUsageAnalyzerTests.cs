namespace RResults.Analyzers.Tests;

public class UnwrapUsageAnalyzerTests
{
    [Test]
    public async Task IsDisabledByDefault() =>
        await Assert.That(UnwrapUsageAnalyzer.Rule.IsEnabledByDefault).IsFalse();

    [Test]
    public async Task OptionUnwraps_AreFlagged() => await Verify<UnwrapUsageAnalyzer>.Flagged(
        "static int M(Option<int> opt) => opt.UnwrapOrThrow() + opt.Expect(\"some\");",
        "is None",
        count: 2);

    [Test]
    public async Task ResultUnwraps_AreFlagged() => await Verify<UnwrapUsageAnalyzer>.Flagged(
        "static int M(Result<int, string> res) => res.UnwrapOrThrow() + res.Expect(\"ok\");",
        "is Err",
        count: 2);

    [Test]
    public async Task ResultErrorUnwraps_AreFlagged() => await Verify<UnwrapUsageAnalyzer>.Flagged(
        "static int M(Result<int, string> res) => res.UnwrapErrorOrThrow().Length + res.ExpectError(\"err\").Length;",
        "is Ok",
        count: 2);

    [Test]
    public async Task SafeAccess_IsNotFlagged() => await Verify<UnwrapUsageAnalyzer>.Clean(
        "static int M(Option<int> opt, Result<int, string> res) => res.UnwrapOr(0) + res.UnwrapOrElse(_ => 1) + opt.Match(x => x, () => 0);");
}
