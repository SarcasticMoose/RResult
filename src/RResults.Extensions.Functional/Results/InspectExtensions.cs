using RResults.Results;

namespace RResults.Extensions.Functional.Results;

/// <summary>Runs an action on, or tests, the value or error without changing the result.</summary>
public static class InspectExtensions
{
    /// <summary>Success and the value matches. Rust: <c>Result::is_ok_and</c>.</summary>
    public static bool IsOkAnd<T, TError>(this Result<T, TError> result, Func<T, bool> predicate)
        where T : notnull
        where TError : notnull
        => result.IsOk && predicate(result._value!);

    /// <summary>Error and it matches. Rust: <c>Result::is_err_and</c>.</summary>
    public static bool IsErrorAnd<T, TError>(this Result<T, TError> result, Func<TError, bool> predicate)
        where T : notnull
        where TError : notnull
        => result.IsError && predicate(result._error!);

    /// <summary>Runs <paramref name="action"/> on the value. Rust: <c>Result::inspect</c>.</summary>
    public static Result<T, TError> Inspect<T, TError>(this Result<T, TError> result, Action<T> action)
        where T : notnull
        where TError : notnull
    {
        if (result.IsOk) action(result._value!);
        return result;
    }

    /// <summary>Runs <paramref name="action"/> on the error. Rust: <c>Result::inspect_err</c>.</summary>
    public static Result<T, TError> InspectError<T, TError>(this Result<T, TError> result, Action<TError> action)
        where T : notnull
        where TError : notnull
    {
        if (result.IsError) action(result._error!);
        return result;
    }
}
