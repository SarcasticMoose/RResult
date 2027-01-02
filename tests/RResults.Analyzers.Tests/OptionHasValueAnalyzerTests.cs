namespace RResults.Analyzers.Tests;

public class OptionHasValueAnalyzerTests
{
    [Test]
    public async Task OptionHasValue_IsFlagged() => await Verify<OptionHasValueAnalyzer>.Flagged(
        "static bool M(Option<int> opt) => opt.HasValue;",
        "'Option<int>.HasValue'");

    [Test]
    public async Task ResultHasValue_IsNotFlagged() => await Verify<OptionHasValueAnalyzer>.Clean(
        "static bool M(Result<int, string> res) => res.HasValue;");

    [Test]
    public async Task NullableHasValue_IsNotFlagged() => await Verify<OptionHasValueAnalyzer>.Clean(
        "static bool M(int? value) => value.HasValue;");

    [Test]
    public async Task PatternMatching_IsNotFlagged() => await Verify<OptionHasValueAnalyzer>.Clean("""
        static string M(Option<int> opt) => opt switch
        {
            Some<int>(var value) => value.ToString(),
            None => "none",
        };
        """);

    [Test]
    public async Task IsSome_IsNotFlagged() => await Verify<OptionHasValueAnalyzer>.Clean(
        "static bool M(Option<int> opt) => opt.IsSome || opt.IsNone;");
}
