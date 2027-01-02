namespace RResults.Analyzers.Tests;

public class EagerArgumentAnalyzerTests
{
    private const string Helpers = """
        static int Compute() => 42;
        static Result<int, string> Fallback() => Result<int, string>.Ok(0);

        """;

    [Test]
    public async Task UnwrapOrWithCall_IsFlagged() => await Verify<EagerArgumentAnalyzer>.Flagged(
        Helpers + "static int M(Result<int, string> res) => res.UnwrapOr(Compute());",
        "use 'UnwrapOrElse'");

    [Test]
    public async Task OkOrWithAllocation_IsFlagged() => await Verify<EagerArgumentAnalyzer>.Flagged(
        "static Result<int, Exception> M(Option<int> opt) => opt.OkOr<int, Exception>(new InvalidOperationException());",
        "use 'OkOrElse'");

    [Test]
    public async Task OkOrWithInterpolatedString_IsFlagged() => await Verify<EagerArgumentAnalyzer>.Flagged(
        "static Result<int, string> M(Option<int> opt, int id) => opt.OkOr($\"missing {id}\");");

    [Test]
    public async Task MapOrWithCall_IsFlagged() => await Verify<EagerArgumentAnalyzer>.Flagged(
        Helpers + "static int M(Result<int, string> res) => res.MapOr(Compute(), x => x * 2);",
        "use 'MapOrElse'");

    [Test]
    public async Task OrAndWithCall_AreFlagged() => await Verify<EagerArgumentAnalyzer>.Flagged(
        Helpers + "static Result<int, string> M(Result<int, string> res) => res.Or(Fallback()).And(Fallback());",
        count: 2);

    [Test]
    public async Task FactoryWithCall_IsFlagged() => await Verify<EagerArgumentAnalyzer>.Flagged(
        Helpers + "static Result<int, string> M(Result<int, string> res) => res.Or(Result<int, string>.Ok(Compute()));");

    [Test]
    public async Task UnwrapOrAsyncWithCall_IsFlagged() => await Verify<EagerArgumentAnalyzer>.Flagged(
        Helpers + "static ValueTask<int> M(Task<Result<int, string>> task) => task.UnwrapOrAsync(Compute());",
        "use 'UnwrapOrElseAsync'");

    [Test]
    public async Task CheapArguments_AreNotFlagged() => await Verify<EagerArgumentAnalyzer>.Clean("""
        const string Missing = "missing";
        static int Field = 1;
        static int M(Result<int, string> res, Option<int> opt, int local, string text)
        {
            var a = res.UnwrapOr(0) + res.UnwrapOr(local) + res.UnwrapOr(Field) + res.UnwrapOr(text.Length) + res.UnwrapOr(default);
            var b = opt.OkOr(Missing).Or(Result<int, string>.Ok(local)).And(new Result<int, string>(new Ok<int>(1)));
            var c = opt.OkOr($"constant {Missing}");
            return a + b.UnwrapOr(0) + c.MapOr(0, x => x);
        }
        """);

    [Test]
    public async Task LazyVariants_AreNotFlagged() => await Verify<EagerArgumentAnalyzer>.Clean(
        Helpers + "static int M(Result<int, string> res) => res.UnwrapOrElse(_ => Compute()) + res.OrElse(_ => Fallback()).UnwrapOr(0);");
}
