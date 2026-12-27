using RResult.Results.Errors;
using RResult.Results.Errors.Extensions;

namespace RResult.Tests.ResultTests.Errors;

public class ErrorExtensionsTests
{
    [Test]
    public async Task ToReadableString_SimpleError_ShouldContainMessage()
    {
        var error = new TestSimpleBaseError("Simple error");

        string result = error.ToReadableString();

        await Assert.That(result).Contains("\"Message\": \"Simple error\"");
        await Assert.That(result).Contains("\"Arguments\": {}");
        await Assert.That(result).Contains("\"Errors\": []");
    }

    [Test]
    public async Task ToReadableString_ErrorWithArgs_ShouldContainArguments()
    {
        var error = new TestFullBaseError(
             args: new Dictionary<string, object> { ["TestArg"] = true },
             nested: Array.Empty<IError>()
        );

        string result = error.ToReadableString();

        await Assert.That(result).Contains("\"Message\": \"Full test error\"");
        await Assert.That(result).Contains("\"TestArg\": true"); 
        await Assert.That(result).Contains("\"Errors\": []");
    }

    [Test]
    public async Task ToReadableString_ErrorWithNested_ShouldContainNestedMessages()
    {
        var nested1 = new TestSimpleBaseError("Nested 1");
        var nested2 = new TestSimpleBaseError("Nested 2");
        var error = new TestBaseErrorWithNested(nested: new[] { nested1, nested2 });

        string result = error.ToReadableString();

        await Assert.That(result).Contains("\"Message\": \"Error with nested errors\"");
        await Assert.That(result).Contains("\"Message\": \"Nested 1\"");
        await Assert.That(result).Contains("\"Message\": \"Nested 2\"");
    }

    [Test]
    public async Task ToReadableString_FullError_ShouldContainEverything()
    {
        var nested = new TestSimpleBaseError("Nested error");
        var error = new TestFullBaseError(
            args: new Dictionary<string, object> { ["TestArg"] = true },
            nested: new[] { nested }
        );

        string result = error.ToReadableString();

        await Assert.That(result).Contains("\"Message\": \"Full test error\"");
        await Assert.That(result).Contains("\"TestArg\": true");
        await Assert.That(result).Contains("\"Errors\": [");
        await Assert.That(result).Contains("\"Message\": \"Nested error\"");
    }

    [Test]
    public async Task ToReadableString_NullError_ShouldReturnEmptyString()
    {
        IError? error = null;

        string result = error.ToReadableString();
        await Assert.That(result).IsEqualTo(string.Empty);
    }
}

internal sealed class TestSimpleBaseError : BaseError
{
    public TestSimpleBaseError(string message = "Simple test error") : base(message) { }
}

internal sealed class TestBaseErrorWithArgs : BaseError
{
    public TestBaseErrorWithArgs(string message = "Error with arguments")
        : base(message, new Dictionary<string, object>
        {
            ["Arg1"] = 123,
            ["Arg2"] = "Value"
        })
    { }
}

internal sealed class TestBaseErrorWithNested : BaseError
{
    public TestBaseErrorWithNested(string message = "Error with nested errors", IEnumerable<IError>? nested = null)
        : base(message, nestedErrors: nested)
    { }
}

internal sealed class TestFullBaseError : BaseError
{
    public TestFullBaseError(string message = "Full test error",
        IDictionary<string, object>? args = null,
        IEnumerable<IError>? nested = null)
        : base(message, new Dictionary<string, object> { ["TestArg"] = true }, nestedErrors: nested)
    { }
}