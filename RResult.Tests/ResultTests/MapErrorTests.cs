using RResult.Extensions.Functional.Results;
using RResult.Results;
using RResult.Results.Errors;

namespace RResult.Tests.ResultTests;

public class NewTypeError(string message) : BaseError(message);

public class MapErrorTests
{
    [Test]
    public async Task MapError()
    {
        var result = Result<int, BaseError>.Error(new TestBaseError("Message"));
        var newTypeError = result.MapError(x => new NewTypeError(x.Message));

        await Assert.That(newTypeError.IsError).IsTrue();
        await Assert.That(newTypeError._error).IsTypeOf<NewTypeError>();
        await Assert.That(newTypeError._error!.Message).IsEqualTo("Message");
    }
}
