using RResults.Results;
using RResults.Results.Errors;

namespace RResults.Extensions.Functional.Results;

public static class UnwrapExtensions
{
    /// <summary>The value, or throws. Rust: <c>Result::unwrap</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is an error or <c>default</c>.</exception>
    public static T UnwrapOrThrow<T, TError>(this Result<T, TError> result)
        where T : notnull
        where TError : notnull
    {
        if (result.IsOk) return result._value!;
        if (result.IsError)
            throw new InvalidOperationException($"Called UnwrapOrThrow on an error: {Describe(result._error!)}");
        throw ResultGuard.NotInitialized();
    }

    /// <summary>The value, or throws with <paramref name="message"/>. Rust: <c>Result::expect</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is an error or <c>default</c>.</exception>
    public static T Expect<T, TError>(this Result<T, TError> result, string message)
        where T : notnull
        where TError : notnull
    {
        if (result.IsOk) return result._value!;
        if (result.IsError) throw new InvalidOperationException($"{message}: {Describe(result._error!)}");
        throw ResultGuard.NotInitialized();
    }

    /// <summary>The error, or throws. Rust: <c>Result::unwrap_err</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is a success or <c>default</c>.</exception>
    public static TError UnwrapErrorOrThrow<T, TError>(this Result<T, TError> result)
        where T : notnull
        where TError : notnull
    {
        if (result.IsError) return result._error!;
        if (result.IsOk)
            throw new InvalidOperationException($"Called UnwrapErrorOrThrow on a success: {result._value}");
        throw ResultGuard.NotInitialized();
    }

    /// <summary>The error, or throws with <paramref name="message"/>. Rust: <c>Result::expect_err</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is a success or <c>default</c>.</exception>
    public static TError ExpectError<T, TError>(this Result<T, TError> result, string message)
        where T : notnull
        where TError : notnull
    {
        if (result.IsError) return result._error!;
        if (result.IsOk) throw new InvalidOperationException($"{message}: {result._value}");
        throw ResultGuard.NotInitialized();
    }

    /// <summary>The value, or <paramref name="defaultValue"/>. Rust: <c>Result::unwrap_or</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static T UnwrapOr<T, TError>(this Result<T, TError> result, T defaultValue)
        where T : notnull
        where TError : notnull
    {
        if (result.IsOk) return result._value!;
        if (result.IsError) return defaultValue;
        throw ResultGuard.NotInitialized();
    }

    /// <summary>The value, or one computed from the error. Rust: <c>Result::unwrap_or_else</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static T UnwrapOrElse<T, TError>(this Result<T, TError> result, Func<TError, T> defaultValue)
        where T : notnull
        where TError : notnull
    {
        if (result.IsOk) return result._value!;
        if (result.IsError) return defaultValue(result._error!);
        throw ResultGuard.NotInitialized();
    }

    /// <summary>The value, or <c>default</c>. Rust: <c>Result::unwrap_or_default</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static T? UnwrapOrDefault<T, TError>(this Result<T, TError> result)
        where T : notnull
        where TError : notnull
    {
        if (result.IsOk) return result._value!;
        if (result.IsError) return default;
        throw ResultGuard.NotInitialized();
    }

    // IError keeps its short Message; any other error type uses ToString(), like Rust's Debug output.
    private static string? Describe<TError>(TError error) where TError : notnull
        => error is IError e ? e.Message : error.ToString();
}
