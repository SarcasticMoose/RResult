using RResults.Extensions.Functional.Results;
using RResults.Results;

namespace RResults.Tests.ResultTests;

public class PartitionTests
{
    private static readonly Result<int, string>[] Mixed =
    [
        Result<int, string>.Ok(1),
        Result<int, string>.Error("a"),
        Result<int, string>.Ok(2),
        Result<int, string>.Error("b"),
    ];

    [Test]
    public async Task Values_YieldsOkValuesInOrder()
        => await Assert.That(Mixed.Values().ToArray()).IsEquivalentTo(new[] { 1, 2 });

    [Test]
    public async Task Errors_YieldsErrorsInOrder()
        => await Assert.That(Mixed.Errors().ToArray()).IsEquivalentTo(new[] { "a", "b" });

    [Test]
    public async Task Partition_SplitsValuesAndErrors()
    {
        var (values, errors) = Mixed.Partition();

        await Assert.That(values).IsEquivalentTo(new[] { 1, 2 });
        await Assert.That(errors).IsEquivalentTo(new[] { "a", "b" });
    }

    [Test]
    public async Task Partition_Empty_ReturnsEmptyArrays()
    {
        var (values, errors) = Array.Empty<Result<int, string>>().Partition();

        await Assert.That(values.Length).IsEqualTo(0);
        await Assert.That(errors.Length).IsEqualTo(0);
    }

    [Test]
    public async Task DefaultElement_Throws()
    {
        Result<int, string>[] withDefault = [Result<int, string>.Ok(1), default];

        await Assert.That(() => withDefault.Values().ToArray()).Throws<InvalidOperationException>();
        await Assert.That(() => withDefault.Errors().ToArray()).Throws<InvalidOperationException>();
        await Assert.That(() => withDefault.Partition()).Throws<InvalidOperationException>();
    }
}
