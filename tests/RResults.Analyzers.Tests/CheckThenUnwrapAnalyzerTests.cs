namespace RResults.Analyzers.Tests;

public class CheckThenUnwrapAnalyzerTests
{
    [Test]
    public async Task IfIsSomeThenUnwrap_IsFlagged() => await Verify<CheckThenUnwrapAnalyzer>.Flagged("""
        static int M(Option<int> opt)
        {
            if (opt.IsSome)
            {
                return opt.UnwrapOrThrow();
            }

            return 0;
        }
        """,
        "'opt is Some<int> some'");

    [Test]
    public async Task TernaryIsOkThenExpect_IsFlagged() => await Verify<CheckThenUnwrapAnalyzer>.Flagged(
        "static int M(Result<int, string> res) => res.IsOk ? res.Expect(\"ok\") : 0;",
        "'res.IsOk'");

    [Test]
    public async Task IsErrorThenUnwrapError_IsFlagged() => await Verify<CheckThenUnwrapAnalyzer>.Flagged(
        "static string M(Result<int, string> res) => res.IsError ? res.UnwrapErrorOrThrow() : \"\";",
        "'res is Err<string> err'");

    [Test]
    public async Task CheckInsideConditionalAnd_IsFlagged() => await Verify<CheckThenUnwrapAnalyzer>.Flagged(
        "static int M(Option<int> opt, bool flag) => flag && opt.IsSome ? opt.Expect(\"some\") : 0;");

    [Test]
    public async Task UnwrapInElseBranch_IsNotFlagged() => await Verify<CheckThenUnwrapAnalyzer>.Clean(
        "static int M(Option<int> opt) => opt.IsNone ? 0 : opt.UnwrapOrThrow();");

    [Test]
    public async Task CheckOnOtherVariable_IsNotFlagged() => await Verify<CheckThenUnwrapAnalyzer>.Clean(
        "static int M(Option<int> a, Option<int> b) => a.IsSome ? b.UnwrapOrThrow() : 0;");

    [Test]
    public async Task MismatchedCheck_IsNotFlagged() => await Verify<CheckThenUnwrapAnalyzer>.Clean(
        "static int M(Result<int, string> res) => res.IsError ? res.UnwrapOrThrow() : 0;");

    [Test]
    public async Task UnwrapInsideLambda_IsNotFlagged() => await Verify<CheckThenUnwrapAnalyzer>.Clean(
        "static Func<int> M(Option<int> opt) => opt.IsSome ? () => opt.UnwrapOrThrow() : () => 0;");
}
