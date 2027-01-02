using RResults.Extensions.Functional.Options;
using RResults.Extensions.Functional.Options.Async;
using RResults.Extensions.Functional.Results;
using RResults.Extensions.Functional.Results.Async;
using RResults.Options;
using RResults.Results;
using RResults.Tests.ResultTests;

namespace RResults.Tests.OptionTests;

// Imports both the Option and Result collection helpers, so each call must bind to the overload for its receiver type.
public class OptionResultOverloadCoexistenceTests
{
    private static Result<int, TestBaseError> Ok(int value) => Result<int, TestBaseError>.Ok(value);
    private static Result<int, TestBaseError> Err() => Result<int, TestBaseError>.Error(new TestBaseError("e"));
    private static Option<int> Some(int value) => Option<int>.Some(value);
    private static Option<int> None => Option<int>.None;

    [Test]
    public async Task Sequence_ResultElements_BindsToResultOverload()
    {
        Result<int, TestBaseError>[] results = [Ok(1), Ok(2)];
        var combined = results.Sequence();

        await Assert.That(combined.IsOk).IsTrue();
        await Assert.That(combined.UnwrapOrThrow()).IsSequenceEqualTo([1, 2]);
    }

    [Test]
    public async Task Sequence_ResultElements_WithError_BindsToResultOverload()
    {
        Result<int, TestBaseError>[] results = [Ok(1), Err()];
        var combined = results.Sequence();

        await Assert.That(combined.IsError).IsTrue();
    }

    [Test]
    public async Task Sequence_OptionElements_BindsToOptionOverload()
    {
        Option<int>[] options = [Some(1), Some(2)];
        var combined = options.Sequence();

        await Assert.That(combined.IsSome).IsTrue();
        await Assert.That(combined.UnwrapOrThrow()).IsSequenceEqualTo([1, 2]);
    }

    [Test]
    public async Task Sequence_OptionElements_WithNone_BindsToOptionOverload()
    {
        Option<int>[] options = [Some(1), None];
        var combined = options.Sequence();

        await Assert.That(combined.IsNone).IsTrue();
    }

    [Test]
    public async Task Traverse_ResultSelector_BindsToResultOverload()
    {
        var source = new[] { 1, 2 };
        var combined = source.Traverse(x => Ok(x));

        await Assert.That(combined.UnwrapOrThrow()).IsSequenceEqualTo([1, 2]);
    }

    [Test]
    public async Task Traverse_OptionSelector_BindsToOptionOverload()
    {
        var source = new[] { 1, 2 };
        var combined = source.Traverse(x => Some(x));

        await Assert.That(combined.UnwrapOrThrow()).IsSequenceEqualTo([1, 2]);
    }

    [Test]
    public async Task TraverseAsync_ResultSelector_BindsToResultOverload()
    {
        var combined = await new[] { 1, 2 }.TraverseAsync(x => new ValueTask<Result<int, TestBaseError>>(Ok(x)));

        await Assert.That(combined.UnwrapOrThrow()).IsSequenceEqualTo([1, 2]);
    }

    [Test]
    public async Task TraverseAsync_OptionSelector_BindsToOptionOverload()
    {
        var combined = await new[] { 1, 2 }.TraverseAsync(x => new ValueTask<Option<int>>(Some(x)));

        await Assert.That(combined.UnwrapOrThrow()).IsSequenceEqualTo([1, 2]);
    }
}
