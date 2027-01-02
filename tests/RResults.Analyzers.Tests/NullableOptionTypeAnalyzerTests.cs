namespace RResults.Analyzers.Tests;

public class NullableOptionTypeAnalyzerTests
{
    [Test]
    public async Task NullableReferenceType_IsFlagged() => await Verify<NullableOptionTypeAnalyzer>.Flagged(
        "static void M(Option<string?> opt) { }",
        "use 'Option<string>'");

    [Test]
    public async Task NullableValueType_IsFlagged() => await Verify<NullableOptionTypeAnalyzer>.Flagged(
        "static void M(Option<int?> opt) { }",
        "use 'Option<int>'");

    [Test]
    public async Task ExplicitNullable_IsFlagged() => await Verify<NullableOptionTypeAnalyzer>.Flagged(
        "static void M(Option<Nullable<int>> opt) { }",
        "use 'Option<int>'");

    [Test]
    public async Task EveryMention_IsFlagged() => await Verify<NullableOptionTypeAnalyzer>.Flagged(
        "static Option<int?> M() => Option<int?>.None;",
        count: 2);

    [Test]
    public async Task NonNullableTypes_AreNotFlagged() => await Verify<NullableOptionTypeAnalyzer>.Clean(
        "static void M(Option<string> a, Option<int> b, Option<int[]> c, Result<int?, string> d) { }");
}
