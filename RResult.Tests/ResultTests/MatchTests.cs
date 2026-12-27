using RResult.Results;
using RResult.Results.Errors;

namespace RResult.Tests.ResultTests;

public class TestBaseError(string? message = null) : BaseError(message ?? "Operation Failed");

public class MatchTests
{
    [Test]
    public async Task Match_ShouldGetOkResult()
    {
        var result = Result<int, TestBaseError>.Ok(1);
        var returned = result.Match(
            ok => ok,
            fail => 0);

        await Assert.That(returned).IsEqualTo(1);
    }

    [Test]
    public async Task Match_ShouldGetFailResult()
    {
        var result = Result<int, TestBaseError>.Error(new TestBaseError());
        var returned = result.Match(
            ok => ok,
            fail => 0);

        await Assert.That(returned).IsEqualTo(0);
    }
}
