
using RResults.Results.Errors;

namespace RResults.Extensions.AspNetCore;

/// <summary>An error that knows which HTTP status code it maps to.</summary>
public interface IHttpError : IError
{
    /// <summary>The HTTP status code of the response, e.g. 404 or 409.</summary>
    int StatusCode { get; }
}
