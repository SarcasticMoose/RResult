using RResults.Options;
using RResults.Results;

namespace RResults.Extensions.Functional.Options;

/// <summary><c>Expect</c> and conversions from an option to a result.</summary>
public static class OptionsExtensions
{
    /// <summary>Returns the contained value if the <see cref="Option{T}"/> is <c>Some</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown if the option is <c>None</c>.</exception>
    public static T Expect<T>(this Option<T> opt, string message)
        => opt.IsSome ? opt._value : throw new InvalidOperationException(message);

    /// <summary><c>Some(v)</c> to <c>Ok(v)</c>, <c>None</c> to <c>Err(error)</c>. Rust: <c>Option::ok_or</c>.</summary>
    public static Result<T, TError> OkOr<T, TError>(this Option<T> opt, TError error)
        where T : notnull
        where TError : notnull
        => opt.IsSome ? Result<T, TError>.Ok(opt._value) : Result<T, TError>.Error(error);

    /// <summary><c>Some(v)</c> to <c>Ok(v)</c>, <c>None</c> to <c>Err(error())</c>. Rust: <c>Option::ok_or_else</c>.</summary>
    public static Result<T, TError> OkOrElse<T, TError>(this Option<T> opt, Func<TError> error)
        where T : notnull
        where TError : notnull
        => opt.IsSome ? Result<T, TError>.Ok(opt._value) : Result<T, TError>.Error(error());
}
