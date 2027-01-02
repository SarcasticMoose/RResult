using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using RResults.Results.Errors;

namespace RResults.Extensions.AspNetCore;

/// <summary>Turns an <see cref="IError"/> into RFC 9457 problem details.</summary>
public static class ProblemDetailsExtensions
{
    /// <summary>Status code used for an error that is not an <see cref="IHttpError"/>.</summary>
    public const int DefaultErrorStatusCode = StatusCodes.Status400BadRequest;

    /// <summary>
    /// The error as RFC 9457 problem details. <see cref="IError.Message"/> becomes <c>detail</c>, and arguments,
    /// when present, become the <c>arguments</c> extension.
    /// </summary>
    /// <remarks>
    /// <c>type</c> and <c>title</c> are ASP.NET Core's defaults for the status code, the same ones a response gets
    /// when it is written, e.g. <c>https://tools.ietf.org/html/rfc9110#section-15.5.5</c> and <c>Not Found</c>.
    /// A status code ASP.NET Core has no <c>type</c> for gets none, which RFC 9457 reads as <c>about:blank</c>,
    /// and the reason phrase as <c>title</c>. Per-request additions, such as <c>traceId</c> from
    /// <c>AddProblemDetails</c>, are made only when the response is written.
    /// <para>
    /// Nested errors become the <c>errors</c> member, shaped as in RFC 9457 section 3: a flat array of
    /// <c>{ "detail", "pointer" }</c> objects, depth first, a parent before its children. <c>pointer</c> comes from
    /// <see cref="IPointerError"/>, or from the nearest parent that has one; an entry with arguments also has an
    /// <c>arguments</c> member. An error that has neither a message nor a pointer gets no entry, but its children do.
    /// An <see cref="IPointerError"/> without nested errors becomes the only entry of <c>errors</c>.
    /// </para>
    /// </remarks>
    /// <param name="error">The error to convert.</param>
    /// <param name="statusCode">
    /// Overrides the status code. Otherwise <see cref="IHttpError.StatusCode"/>, or <see cref="DefaultErrorStatusCode"/>.
    /// </param>
    public static ProblemDetails ToProblemDetails(this IError error, int? statusCode = null)
        => error.ToProblemHttpResult(statusCode).ProblemDetails;

    /// <summary>The error as a <c>ProblemHttpResult</c>, holding <see cref="ToProblemDetails"/>.</summary>
    internal static ProblemHttpResult ToProblemHttpResult(this IError error, int? statusCode)
    {
        ArgumentNullException.ThrowIfNull(error);

        var status = ResolveStatusCode(error, statusCode);
        var problem = Create(error, status);

        // The result fills type and title from ASP.NET Core's table of defaults, in this same instance.
        var result = TypedResults.Problem(problem);
        problem.Title ??= ReasonPhrases.GetReasonPhrase(status) is { Length: > 0 } phrase ? phrase : null;
        return result;
    }

    private static ProblemDetails Create(IError error, int status)
    {
        var problem = new ProblemDetails
        {
            Status = status,
            Detail = NullIfEmpty(error.Message),
        };

        var hasErrors = error.Errors.Count > 0 || error is IPointerError;
        if (error.Arguments.Count == 0 && !hasErrors)
            return problem;

        // Reuse the library's JSON shape so arguments serialize the same way everywhere,
        // and so the extensions hold JsonNodes rather than arbitrary objects (trim/AOT safe).
        var json = JsonNode.Parse(error.ToReadableString())!.AsObject();

        if (error.Arguments.Count > 0)
            problem.Extensions["arguments"] = json[nameof(IError.Arguments)]!.DeepClone();

        if (hasErrors)
        {
            var errors = new JsonArray();
            if (error.Errors.Count > 0)
                AddNestedEntries(errors, error, json, NullIfEmpty((error as IPointerError)?.Pointer));
            else
                AddEntry(errors, error, json, inherited: null);
            problem.Extensions["errors"] = errors;
        }

        return problem;
    }

    private static void AddNestedEntries(JsonArray entries, IError parent, JsonObject parentJson, string? pointer)
    {
        var nestedJson = parentJson[nameof(IError.Errors)]!.AsArray();
        var index = 0;
        foreach (var nested in parent.Errors)
        {
            var json = nestedJson[index++]!.AsObject();
            var nestedPointer = AddEntry(entries, nested, json, pointer);
            AddNestedEntries(entries, nested, json, nestedPointer);
        }
    }

    // Adds the entry for one error, if it has anything to say, and returns the pointer its children inherit.
    private static string? AddEntry(JsonArray entries, IError error, JsonObject json, string? inherited)
    {
        var own = NullIfEmpty((error as IPointerError)?.Pointer);
        var pointer = own ?? inherited;
        var detail = NullIfEmpty(error.Message);
        if (detail is null && own is null)
            return pointer;

        var entry = new JsonObject();
        if (detail is not null)
            entry["detail"] = detail;
        if (pointer is not null)
            entry["pointer"] = pointer;
        if (json[nameof(IError.Arguments)] is JsonObject { Count: > 0 } arguments)
            entry["arguments"] = arguments.DeepClone();

        entries.Add((JsonNode)entry);
        return pointer;
    }

    private static string? NullIfEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;

    internal static int ResolveStatusCode(object error, int? statusCode) =>
        statusCode ?? (error as IHttpError)?.StatusCode ?? DefaultErrorStatusCode;
}
