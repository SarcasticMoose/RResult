using RResults.Options;
using RResults.Results;

namespace RResults.Extensions.Functional.Results;

/// <summary>Converts results to enumerables and swaps <c>Result</c> and <c>Option</c> nesting.</summary>
public static class ConversionExtensions
{
    /// <summary><c>Result&lt;Option&lt;T&gt;, E&gt;</c> to <c>Option&lt;Result&lt;T, E&gt;&gt;</c>. Rust: <c>Result::transpose</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is <c>default</c>.</exception>
    public static Option<Result<T, TError>> Transpose<T, TError>(this Result<Option<T>, TError> result)
        where T : notnull
        where TError : notnull
    {
        if (result.IsOk)
        {
            var option = result._value;
            return option.IsSome
                ? Option<Result<T, TError>>.Some(Result<T, TError>.Ok(option._value))
                : Option<Result<T, TError>>.None;
        }

        if (result.IsError) return Option<Result<T, TError>>.Some(Result<T, TError>.Error(result._error!));
        throw ResultGuard.NotInitialized();
    }

    /// <summary><c>Option&lt;Result&lt;T, E&gt;&gt;</c> to <c>Result&lt;Option&lt;T&gt;, E&gt;</c>. Rust: <c>Option::transpose</c>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the contained result is <c>default</c>.</exception>
    public static Result<Option<T>, TError> Transpose<T, TError>(this Option<Result<T, TError>> option)
        where T : notnull
        where TError : notnull
    {
        if (option.IsNone) return Result<Option<T>, TError>.Ok(Option<T>.None);
        return option._value.Map(Option<T>.Some);
    }

    /// <summary>The value as a sequence of zero or one. Rust: <c>Result::iter</c>.</summary>
    public static ResultEnumerable<T> AsEnumerable<T, TError>(this Result<T, TError> result)
        where T : notnull
        where TError : notnull
        => new(result.IsOk, result._value!);
}
