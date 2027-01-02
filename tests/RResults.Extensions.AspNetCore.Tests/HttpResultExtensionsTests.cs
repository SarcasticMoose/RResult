using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using RResults.Options;
using RResults.Results;
using RResults.Results.Errors;

namespace RResults.Extensions.AspNetCore.Tests;

using Microsoft.AspNetCore.Http.HttpResults;

public class HttpResultExtensionsTests
{
    private static readonly User Alice = new(1, "Alice");

    private static Result<User, IError> Success() => Result<User, IError>.Ok(Alice);

    private static Result<User, IError> Failure(IError error) => Result<User, IError>.Error(error);

    [Test]
    public async Task ToHttpResult_Ok_Returns200WithValue()
    {
        var result = Success().ToHttpResult().Result;

        await Assert.That(result).IsTypeOf<Ok<User>>();
        await Assert.That(((Ok<User>)result).Value).IsEqualTo(Alice);
        await Assert.That(((Ok<User>)result).StatusCode).IsEqualTo(200);
    }

    [Test]
    public async Task ToHttpResult_Error_ReturnsProblemWithDefaultStatus()
    {
        var result = Failure(new ValidationError("Name is required")).ToHttpResult().Result;

        var problem = ((ProblemHttpResult)result).ProblemDetails;
        await Assert.That(((ProblemHttpResult)result).StatusCode).IsEqualTo(400);
        await Assert.That(problem.Status).IsEqualTo(400);
        await Assert.That(problem.Title).IsEqualTo("Bad Request");
        await Assert.That(problem.Detail).IsEqualTo("Name is required");
    }

    [Test]
    public async Task ToHttpResult_HttpError_UsesItsStatusCode()
    {
        var result = Failure(new NotFoundError("No user 7")).ToHttpResult().Result;

        await Assert.That(((ProblemHttpResult)result).StatusCode).IsEqualTo(404);
        await Assert.That(((ProblemHttpResult)result).ProblemDetails.Title).IsEqualTo("Not Found");
    }

    [Test]
    public async Task ToHttpResult_ExplicitStatus_WinsOverHttpError()
    {
        var result = Failure(new NotFoundError("gone")).ToHttpResult(errorStatusCode: 410).Result;

        await Assert.That(((ProblemHttpResult)result).StatusCode).IsEqualTo(410);
    }

    [Test]
    public async Task ToCreatedHttpResult_Ok_Returns201WithLocation()
    {
        var result = Success().ToCreatedHttpResult(u => $"/users/{u.Id}").Result;

        var created = (Created<User>)result;
        await Assert.That(created.StatusCode).IsEqualTo(201);
        await Assert.That(created.Location).IsEqualTo("/users/1");
        await Assert.That(created.Value).IsEqualTo(Alice);
    }

    [Test]
    public async Task ToCreatedHttpResult_Error_ReturnsProblem()
    {
        var result = Failure(new ValidationError("bad")).ToCreatedHttpResult(u => $"/users/{u.Id}").Result;

        await Assert.That(result).IsTypeOf<ProblemHttpResult>();
    }

    [Test]
    public async Task ToNoContentHttpResult_Ok_Returns204()
    {
        var result = Success().ToNoContentHttpResult().Result;

        await Assert.That(result).IsTypeOf<NoContent>();
    }

    [Test]
    public async Task ToNoContentHttpResult_Error_ReturnsProblem()
    {
        var result = Failure(new NotFoundError("missing")).ToNoContentHttpResult().Result;

        await Assert.That(((ProblemHttpResult)result).StatusCode).IsEqualTo(404);
    }

    [Test]
    public async Task ToHttpResult_CustomMapping_WorksWithAnyErrorType()
    {
        var ok = Result<int, string>.Ok(5)
            .ToHttpResult(v => TypedResults.Accepted("/jobs/5", v), e => TypedResults.Conflict(e)).Result;
        var err = Result<int, string>.Error("taken")
            .ToHttpResult(v => TypedResults.Accepted("/jobs/5", v), e => TypedResults.Conflict(e)).Result;

        await Assert.That(ok).IsTypeOf<Accepted<int>>();
        await Assert.That(((Conflict<string>)err).Value).IsEqualTo("taken");
    }

    [Test]
    public async Task Option_Some_Returns200()
    {
        var result = Option<User>.Some(Alice).ToHttpResult().Result;

        await Assert.That(((Ok<User>)result).Value).IsEqualTo(Alice);
    }

    [Test]
    public async Task Option_None_Returns404()
    {
        var result = Option<User>.None.ToHttpResult().Result;

        await Assert.That(result).IsTypeOf<NotFound>();
    }

    [Test]
    public async Task Default_Result_Throws()
    {
#pragma warning disable RR0004 // the test checks what a default result does
        await Assert.That(() => default(Result<User, IError>).ToHttpResult())
            .Throws<InvalidOperationException>();
#pragma warning restore RR0004
    }

    private static async ValueTask<TValue> Pending<TValue>(TValue value)
    {
        await Task.Yield();
        return value;
    }

    [Test]
    public async Task ValueTask_Variants_Completed_AndPending()
    {
        foreach (var pending in new[] { false, true })
        {
            ValueTask<TValue> Source<TValue>(TValue value) => pending ? Pending(value) : ValueTask.FromResult(value);

            var ok = await Source(Success()).ToHttpResultAsync();
            var created = await Source(Success()).ToCreatedHttpResultAsync(u => $"/users/{u.Id}");
            var noContent = await Source(Failure(new NotFoundError("x"))).ToNoContentHttpResultAsync();
            var custom = await Source(Success())
                .ToHttpResultAsync(u => TypedResults.Ok(u.Name), _ => TypedResults.BadRequest());
            var none = await Source(Option<User>.None).ToHttpResultAsync();

            await Assert.That(ok.Result).IsTypeOf<Ok<User>>();
            await Assert.That(((Created<User>)created.Result).Location).IsEqualTo("/users/1");
            await Assert.That(((ProblemHttpResult)noContent.Result).StatusCode).IsEqualTo(404);
            await Assert.That(((Ok<string>)custom.Result).Value).IsEqualTo("Alice");
            await Assert.That(none.Result).IsTypeOf<NotFound>();
        }
    }

    [Test]
    public async Task Task_Variants_AwaitAndConvert()
    {
        var ok = await Task.FromResult(Success()).ToHttpResultAsync();
        var created = await Task.FromResult(Success()).ToCreatedHttpResultAsync(u => $"/users/{u.Id}");
        var noContent = await Task.FromResult(Failure(new NotFoundError("x"))).ToNoContentHttpResultAsync();
        var custom = await Task.FromResult(Success())
            .ToHttpResultAsync(u => TypedResults.Ok(u.Name), _ => TypedResults.BadRequest());
        var none = await Task.FromResult(Option<User>.None).ToHttpResultAsync();

        await Assert.That(ok.Result).IsTypeOf<Ok<User>>();
        await Assert.That(created.Result).IsTypeOf<Created<User>>();
        await Assert.That(noContent.Result).IsTypeOf<ProblemHttpResult>();
        await Assert.That(((Ok<string>)custom.Result).Value).IsEqualTo("Alice");
        await Assert.That(none.Result).IsTypeOf<NotFound>();
    }

    [Test]
    public async Task ValueTask_Pending_Error_ReturnsProblem()
    {
        var result = await Pending(Failure(new ValidationError("bad"))).ToHttpResultAsync(errorStatusCode: 422);

        await Assert.That(((ProblemHttpResult)result.Result).StatusCode).IsEqualTo(422);
    }

    [Test]
    public async Task Executing_Problem_IsRfc9457_WithAspNetDefaults()
    {
        var context = new DefaultHttpContext
        {
            RequestServices = new ServiceCollection().AddLogging().AddProblemDetails().BuildServiceProvider(),
            Response = { Body = new MemoryStream() },
        };

        var error = new ValidationError("Your request is not valid.", nested:
            [new FieldError("must be a positive integer", "#/age")]);
        await (await Pending(Failure(error)).ToHttpResultAsync()).ExecuteAsync(context);

        context.Response.Body.Position = 0;
        var body = System.Text.Json.Nodes.JsonNode.Parse(context.Response.Body)!.AsObject();

        await Assert.That(context.Response.ContentType).IsEqualTo("application/problem+json");
        await Assert.That(body["type"]!.GetValue<string>()).IsEqualTo("https://tools.ietf.org/html/rfc9110#section-15.5.1");
        await Assert.That(body["title"]!.GetValue<string>()).IsEqualTo("Bad Request");
        await Assert.That(body["status"]!.GetValue<int>()).IsEqualTo(400);
        await Assert.That(body["detail"]!.GetValue<string>()).IsEqualTo("Your request is not valid.");
        await Assert.That(body["errors"]!.ToJsonString())
            .IsEqualTo("""[{"detail":"must be a positive integer","pointer":"#/age"}]""");
        await Assert.That(body.ContainsKey("traceId")).IsTrue();
    }

    [Test]
    public async Task Executing_Problem_WritesProblemJson()
    {
        var context = new DefaultHttpContext
        {
            RequestServices = new ServiceCollection()
                .AddLogging()
                .BuildServiceProvider(),
            Response = { Body = new MemoryStream() },
        };

        var error = new ValidationError("Invalid user", new Dictionary<string, object> { ["field"] = "name" });
        await Failure(error).ToHttpResult().ExecuteAsync(context);

        context.Response.Body.Position = 0;
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync();

        await Assert.That(context.Response.StatusCode).IsEqualTo(400);
        await Assert.That(context.Response.ContentType).IsEqualTo("application/problem+json");
        await Assert.That(body).Contains("\"detail\":\"Invalid user\"");
        await Assert.That(body).Contains("\"arguments\":{\"field\":\"name\"}");
    }
}
