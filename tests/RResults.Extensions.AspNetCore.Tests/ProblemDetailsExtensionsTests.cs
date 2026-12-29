using System.Text.Json.Nodes;
using RResults.Results.Errors;

namespace RResults.Extensions.AspNetCore.Tests;

public class ProblemDetailsExtensionsTests
{
    [Test]
    public async Task Error_WithoutArgumentsOrNested_HasNoExtensions()
    {
        var problem = new ValidationError("bad").ToProblemDetails();

        await Assert.That(problem.Extensions.Count).IsEqualTo(0);
    }

    [Test]
    public async Task EmptyMessage_GivesNullDetail()
    {
        var problem = new ValidationError(string.Empty).ToProblemDetails();

        await Assert.That(problem.Detail).IsNull();
    }

    [Test]
    [Arguments(400, "https://tools.ietf.org/html/rfc9110#section-15.5.1", "Bad Request")]
    [Arguments(404, "https://tools.ietf.org/html/rfc9110#section-15.5.5", "Not Found")]
    [Arguments(409, "https://tools.ietf.org/html/rfc9110#section-15.5.10", "Conflict")]
    [Arguments(422, "https://tools.ietf.org/html/rfc4918#section-11.2", "Unprocessable Entity")]
    [Arguments(500, "https://tools.ietf.org/html/rfc9110#section-15.6.1", "Internal Server Error")]
    public async Task Type_AndTitle_AreAspNetCoreDefaults(int status, string type, string title)
    {
        var problem = new ValidationError("x").ToProblemDetails(status);

        await Assert.That(problem.Type).IsEqualTo(type);
        await Assert.That(problem.Title).IsEqualTo(title);
    }

    [Test]
    public async Task StatusWithoutAspNetCoreType_HasNoType_AndReasonPhraseTitle()
    {
        var problem = new ValidationError("x").ToProblemDetails(429);

        await Assert.That(problem.Type).IsNull();
        await Assert.That(problem.Title).IsEqualTo("Too Many Requests");
    }

    [Test]
    public async Task HttpError_StatusCode_DrivesType()
    {
        var problem = new NotFoundError("No user 7").ToProblemDetails();

        await Assert.That(problem.Status).IsEqualTo(404);
        await Assert.That(problem.Type).IsEqualTo("https://tools.ietf.org/html/rfc9110#section-15.5.5");
    }

    [Test]
    public async Task UnknownStatus_GivesNullTitle()
    {
        var problem = new ValidationError("x").ToProblemDetails(599);

        await Assert.That(problem.Status).IsEqualTo(599);
        await Assert.That(problem.Type).IsNull();
        await Assert.That(problem.Title).IsNull();
    }

    [Test]
    public async Task Arguments_BecomeArgumentsExtension()
    {
        var error = new ValidationError("bad", new Dictionary<string, object> { ["min"] = 3, ["field"] = "name" });

        var arguments = (JsonObject)error.ToProblemDetails().Extensions["arguments"]!;

        await Assert.That(arguments["min"]!.GetValue<int>()).IsEqualTo(3);
        await Assert.That(arguments["field"]!.GetValue<string>()).IsEqualTo("name");
    }

    [Test]
    public async Task NestedErrors_BecomeFlatRfc9457Entries()
    {
        var inner = new ValidationError("too short", new Dictionary<string, object> { ["min"] = 3 });
        var middle = new ValidationError("name invalid", nested: [inner]);
        var plain = new ValidationError("email missing");
        var error = new ValidationError("Validation failed", nested: [middle, plain]);

        var problem = error.ToProblemDetails();
        var errors = (JsonArray)problem.Extensions["errors"]!;

        await Assert.That(problem.Extensions.ContainsKey("arguments")).IsFalse();
        await Assert.That(errors.Count).IsEqualTo(3);
        await Assert.That(errors[0]!.ToJsonString()).IsEqualTo("""{"detail":"name invalid"}""");
        await Assert.That(errors[1]!.ToJsonString()).IsEqualTo("""{"detail":"too short","arguments":{"min":3}}""");
        await Assert.That(errors[2]!.ToJsonString()).IsEqualTo("""{"detail":"email missing"}""");
    }

    [Test]
    public async Task PointerErrors_GivePointer_InheritedByChildren()
    {
        var error = new ValidationError("Validation failed", nested:
        [
            new FieldError("must be a positive integer", "#/age"),
            new FieldError(string.Empty, "#/profile", [new ValidationError("color is required")]),
        ]);

        var errors = (JsonArray)error.ToProblemDetails().Extensions["errors"]!;

        await Assert.That(errors.ToJsonString()).IsEqualTo(
            """[{"detail":"must be a positive integer","pointer":"#/age"},{"pointer":"#/profile"},{"detail":"color is required","pointer":"#/profile"}]""");
    }

    [Test]
    public async Task EntryWithoutDetailOrPointer_IsSkipped_ButChildrenKept()
    {
        var error = new ValidationError("x", nested: [new ValidationError(string.Empty, nested: [new ValidationError("leaf")])]);

        var errors = (JsonArray)error.ToProblemDetails().Extensions["errors"]!;

        await Assert.That(errors.ToJsonString()).IsEqualTo("""[{"detail":"leaf"}]""");
    }

    [Test]
    public async Task TopLevelPointerError_WithoutNested_IsTheOnlyEntry()
    {
        var problem = new FieldError("must be a positive integer", "#/age").ToProblemDetails();

        await Assert.That(problem.Detail).IsEqualTo("must be a positive integer");
        await Assert.That(((JsonArray)problem.Extensions["errors"]!).ToJsonString())
            .IsEqualTo("""[{"detail":"must be a positive integer","pointer":"#/age"}]""");
    }

    [Test]
    public async Task NullError_Throws()
    {
        await Assert.That(() => ((IError)null!).ToProblemDetails()).Throws<ArgumentNullException>();
    }
}
