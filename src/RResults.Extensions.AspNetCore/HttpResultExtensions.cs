using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Http;
using RResults.Options;
using RResults.Results;
using RResults.Results.Errors;
using HttpResult = Microsoft.AspNetCore.Http.IResult;

namespace RResults.Extensions.AspNetCore;

// Inside the namespace so HttpResults.Ok<T> wins over RResults.Results.Ok<T>.
using Microsoft.AspNetCore.Http.HttpResults;

/// <summary>
/// Turns results and options into typed ASP.NET Core HTTP results. The typed <see cref="Results{TResult1,TResult2}"/>
/// return values describe every response to OpenAPI, and work in minimal APIs and controllers alike.
/// </summary>
/// <remarks>Every method throws <see cref="InvalidOperationException"/> on <c>default(Result&lt;T, TError&gt;)</c>.</remarks>
public static class HttpResultExtensions
{
    // What Results<TResult1, TResult2> asks of its type arguments.
    private const DynamicallyAccessedMemberTypes ResultMembers =
        DynamicallyAccessedMemberTypes.PublicMethods | DynamicallyAccessedMemberTypes.NonPublicMethods;

    /// <summary><c>200 OK</c> with the value, or the error as problem details.</summary>
    /// <param name="result">The result to convert.</param>
    /// <param name="errorStatusCode">
    /// Status code for an error. Otherwise <see cref="IHttpError.StatusCode"/>, or <c>400</c>.
    /// </param>
    public static Results<Ok<T>, ProblemHttpResult> ToHttpResult<T, TError>(
        this Result<T, TError> result,
        int? errorStatusCode = null)
        where T : notnull
        where TError : IError
    {
        return result.Match<Results<Ok<T>, ProblemHttpResult>>(
            value => TypedResults.Ok(value),
            error => Problem(error, errorStatusCode));
    }

    /// <summary><c>201 Created</c> with the value and a <c>Location</c> header, or the error as problem details.</summary>
    /// <param name="result">The result to convert.</param>
    /// <param name="location">Builds the URI of the created resource from the value.</param>
    /// <param name="errorStatusCode">
    /// Status code for an error. Otherwise <see cref="IHttpError.StatusCode"/>, or <c>400</c>.
    /// </param>
    public static Results<Created<T>, ProblemHttpResult> ToCreatedHttpResult<T, TError>(
        this Result<T, TError> result,
        Func<T, string?> location,
        int? errorStatusCode = null)
        where T : notnull
        where TError : IError
    {
        ArgumentNullException.ThrowIfNull(location);

        return result.Match<Results<Created<T>, ProblemHttpResult>>(
            value => TypedResults.Created(location(value), value),
            error => Problem(error, errorStatusCode));
    }

    /// <summary><c>204 No Content</c>, dropping the value, or the error as problem details.</summary>
    /// <param name="result">The result to convert.</param>
    /// <param name="errorStatusCode">
    /// Status code for an error. Otherwise <see cref="IHttpError.StatusCode"/>, or <c>400</c>.
    /// </param>
    public static Results<NoContent, ProblemHttpResult> ToNoContentHttpResult<T, TError>(
        this Result<T, TError> result,
        int? errorStatusCode = null)
        where T : notnull
        where TError : IError
    {
        return result.Match<Results<NoContent, ProblemHttpResult>>(
            _ => TypedResults.NoContent(),
            error => Problem(error, errorStatusCode));
    }

    /// <summary>
    /// Maps each case to an HTTP result of your choice. Works with any error type, not only <see cref="IError"/>.
    /// </summary>
    public static Results<TOk, TErr> ToHttpResult<T, TError,
        [DynamicallyAccessedMembers(ResultMembers)] TOk,
        [DynamicallyAccessedMembers(ResultMembers)] TErr>(
        this Result<T, TError> result,
        Func<T, TOk> ok,
        Func<TError, TErr> error)
        where T : notnull
        where TError : notnull
        where TOk : HttpResult
        where TErr : HttpResult
    {
        ArgumentNullException.ThrowIfNull(ok);
        ArgumentNullException.ThrowIfNull(error);

        return result.Match<Results<TOk, TErr>>(
            value => ok(value),
            e => error(e));
    }

    /// <summary><c>200 OK</c> with the value when <c>Some</c>, otherwise <c>404 Not Found</c>.</summary>
    public static Results<Ok<T>, NotFound> ToHttpResult<T>(this Option<T> option)
    {
        return option.Match<Results<Ok<T>, NotFound>>(
            value => TypedResults.Ok(value),
            () => TypedResults.NotFound());
    }

    /// <inheritdoc cref="ToHttpResult{T, TError}(Result{T, TError}, int?)"/>
    public static async ValueTask<Results<Ok<T>, ProblemHttpResult>> ToHttpResultAsync<T, TError>(
        this ValueTask<Result<T, TError>> result,
        int? errorStatusCode = null)
        where T : notnull
        where TError : IError
        => (await result.ConfigureAwait(false)).ToHttpResult(errorStatusCode);

    /// <inheritdoc cref="ToHttpResult{T, TError}(Result{T, TError}, int?)"/>
    public static async ValueTask<Results<Ok<T>, ProblemHttpResult>> ToHttpResultAsync<T, TError>(
        this Task<Result<T, TError>> result,
        int? errorStatusCode = null)
        where T : notnull
        where TError : IError
        => (await result.ConfigureAwait(false)).ToHttpResult(errorStatusCode);

    /// <inheritdoc cref="ToCreatedHttpResult{T, TError}(Result{T, TError}, Func{T, string?}, int?)"/>
    public static async ValueTask<Results<Created<T>, ProblemHttpResult>> ToCreatedHttpResultAsync<T, TError>(
        this ValueTask<Result<T, TError>> result,
        Func<T, string?> location,
        int? errorStatusCode = null)
        where T : notnull
        where TError : IError
        => (await result.ConfigureAwait(false)).ToCreatedHttpResult(location, errorStatusCode);

    /// <inheritdoc cref="ToCreatedHttpResult{T, TError}(Result{T, TError}, Func{T, string?}, int?)"/>
    public static async ValueTask<Results<Created<T>, ProblemHttpResult>> ToCreatedHttpResultAsync<T, TError>(
        this Task<Result<T, TError>> result,
        Func<T, string?> location,
        int? errorStatusCode = null)
        where T : notnull
        where TError : IError
        => (await result.ConfigureAwait(false)).ToCreatedHttpResult(location, errorStatusCode);

    /// <inheritdoc cref="ToNoContentHttpResult{T, TError}(Result{T, TError}, int?)"/>
    public static async ValueTask<Results<NoContent, ProblemHttpResult>> ToNoContentHttpResultAsync<T, TError>(
        this ValueTask<Result<T, TError>> result,
        int? errorStatusCode = null)
        where T : notnull
        where TError : IError
        => (await result.ConfigureAwait(false)).ToNoContentHttpResult(errorStatusCode);

    /// <inheritdoc cref="ToNoContentHttpResult{T, TError}(Result{T, TError}, int?)"/>
    public static async ValueTask<Results<NoContent, ProblemHttpResult>> ToNoContentHttpResultAsync<T, TError>(
        this Task<Result<T, TError>> result,
        int? errorStatusCode = null)
        where T : notnull
        where TError : IError
        => (await result.ConfigureAwait(false)).ToNoContentHttpResult(errorStatusCode);

    /// <inheritdoc cref="ToHttpResult{T, TError, TOk, TErr}(Result{T, TError}, Func{T, TOk}, Func{TError, TErr})"/>
    public static async ValueTask<Results<TOk, TErr>> ToHttpResultAsync<T, TError,
        [DynamicallyAccessedMembers(ResultMembers)] TOk,
        [DynamicallyAccessedMembers(ResultMembers)] TErr>(
        this ValueTask<Result<T, TError>> result,
        Func<T, TOk> ok,
        Func<TError, TErr> error)
        where T : notnull
        where TError : notnull
        where TOk : HttpResult
        where TErr : HttpResult
        => (await result.ConfigureAwait(false)).ToHttpResult(ok, error);

    /// <inheritdoc cref="ToHttpResult{T, TError, TOk, TErr}(Result{T, TError}, Func{T, TOk}, Func{TError, TErr})"/>
    public static async ValueTask<Results<TOk, TErr>> ToHttpResultAsync<T, TError,
        [DynamicallyAccessedMembers(ResultMembers)] TOk,
        [DynamicallyAccessedMembers(ResultMembers)] TErr>(
        this Task<Result<T, TError>> result,
        Func<T, TOk> ok,
        Func<TError, TErr> error)
        where T : notnull
        where TError : notnull
        where TOk : HttpResult
        where TErr : HttpResult
        => (await result.ConfigureAwait(false)).ToHttpResult(ok, error);

    /// <inheritdoc cref="ToHttpResult{T}(Option{T})"/>
    public static async ValueTask<Results<Ok<T>, NotFound>> ToHttpResultAsync<T>(
        this ValueTask<Option<T>> option)
        => (await option.ConfigureAwait(false)).ToHttpResult();

    /// <inheritdoc cref="ToHttpResult{T}(Option{T})"/>
    public static async ValueTask<Results<Ok<T>, NotFound>> ToHttpResultAsync<T>(
        this Task<Option<T>> option)
        => (await option.ConfigureAwait(false)).ToHttpResult();

    private static ProblemHttpResult Problem(IError error, int? statusCode) =>
        error.ToProblemHttpResult(statusCode);
}
