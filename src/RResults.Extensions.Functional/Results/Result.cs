using RResults.Results;

namespace RResults.Extensions.Functional.Results;

/// <summary>Helpers for creating results from code that throws exceptions.</summary>
public static partial class Result
{
    /// <summary>Runs <paramref name="func"/> and turns an exception into an error.</summary>
    public static Result<T, TError> Try<T, TError>(Func<T> func, Func<Exception, TError> mapException)
        where T : notnull
        where TError : notnull
    {
        try
        {
            return Result<T, TError>.Ok(func());
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return Result<T, TError>.Error(mapException(exception));
        }
    }
}
