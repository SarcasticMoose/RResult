namespace RResults.Analyzers.Tests;

public class UnusedResultAnalyzerTests
{
    private const string Save = """
        static Result<int, string> Save() => Result<int, string>.Ok(1);
        static Task<Result<int, string>> SaveAsync() => Task.FromResult(Save());
        static ValueTask<Result<int, string>> SaveValueAsync() => new(Save());
        """;

    [Test]
    public async Task DiscardedCall_IsFlagged() => await Verify<UnusedResultAnalyzer>.Flagged(
        Save + "static void M() { Save(); }",
        "'Save'");

    [Test]
    public async Task DiscardedAwait_IsFlagged() => await Verify<UnusedResultAnalyzer>.Flagged(
        Save + "static async Task M() { await SaveAsync(); await SaveValueAsync(); }",
        count: 2);

    [Test]
    public async Task DiscardedAwaitWithConfigureAwait_NamesTheCall() => await Verify<UnusedResultAnalyzer>.Flagged(
        Save + "static async Task M() { await SaveAsync().ConfigureAwait(false); }",
        "'SaveAsync'");

    [Test]
    public async Task UnawaitedTask_IsFlagged() => await Verify<UnusedResultAnalyzer>.Flagged(
        Save + "static void M() { SaveAsync(); }",
        "'SaveAsync'");

    [Test]
    public async Task DiscardedChain_IsFlagged() => await Verify<UnusedResultAnalyzer>.Flagged(
        Save + "static void M() { Save().Map(x => x + 1); }",
        "'Map'");

    [Test]
    public async Task InspectOnCall_IsFlagged() => await Verify<UnusedResultAnalyzer>.Flagged(
        Save + "static void M() { Save().Inspect(x => Console.WriteLine(x)); }",
        "'Inspect'");

    [Test]
    public async Task InspectOnVariable_IsNotFlagged() => await Verify<UnusedResultAnalyzer>.Clean(
        Save + """
        static async Task M(Result<int, string> res)
        {
            res.Inspect(x => Console.WriteLine(x));
            res.InspectError(e => Console.WriteLine(e));
            await res.InspectAsync((Func<int, Task>)(x => Task.CompletedTask));
        }
        """);

    [Test]
    public async Task ExplicitDiscard_IsNotFlagged() => await Verify<UnusedResultAnalyzer>.Clean(
        Save + "static async Task M() { _ = Save(); _ = await SaveAsync(); }");

    [Test]
    public async Task UsedResult_IsNotFlagged() => await Verify<UnusedResultAnalyzer>.Clean(
        Save + """
        static async Task<int> M()
        {
            var a = Save();
            var b = await SaveAsync();
            return a.UnwrapOr(0) + b.UnwrapOr(0) + (Save() is Ok<int> ok ? ok.Value : 0);
        }
        """);

    [Test]
    public async Task OtherReturnTypes_AreNotFlagged() => await Verify<UnusedResultAnalyzer>.Clean(
        "static int Count() => 1; static Option<int> Find() => Option<int>.None; static void M() { Count(); Find(); }");
}
