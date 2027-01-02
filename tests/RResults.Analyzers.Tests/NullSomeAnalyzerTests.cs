namespace RResults.Analyzers.Tests;

public class NullSomeAnalyzerTests
{
    [Test]
    public async Task SomeNull_IsFlagged() => await Verify<NullSomeAnalyzer>.Flagged(
        "static Option<string> M() => Option<string>.Some(null!);",
        "Option<string>.None");

    [Test]
    public async Task SomeDefaultOfReferenceType_IsFlagged() => await Verify<NullSomeAnalyzer>.Flagged(
        "static Option<string> M() => Option<string>.Some(default!);");

    [Test]
    public async Task NewSomeNull_IsFlagged() => await Verify<NullSomeAnalyzer>.Flagged(
        "static Option<string> M() => new Some<string>(null!);",
        "'new Some<string>'");

    [Test]
    public async Task SomeNullOfNullableValueType_IsFlagged() => await Verify<NullSomeAnalyzer>.Flagged(
        "static Option<int?> M() => Option<int?>.Some(null);");

    [Test]
    public async Task SomeValue_IsNotFlagged() => await Verify<NullSomeAnalyzer>.Clean(
        "static object[] M(string s) => [Option<string>.Some(s), new Some<string>(\"x\"), Option<int>.Some(default)];");
}
