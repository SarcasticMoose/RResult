using RResults.Results.Errors;

namespace RResults.Extensions.AspNetCore;

/// <summary>
/// An error about one part of the request, such as a field. It becomes the <c>pointer</c> of its entry in the
/// <c>errors</c> member of the problem details, as in RFC 9457 section 3.
/// </summary>
public interface IPointerError : IError
{
    /// <summary>An RFC 6901 JSON Pointer to the part of the request, as a URI fragment, e.g. <c>#/profile/color</c>.</summary>
    string Pointer { get; }
}
