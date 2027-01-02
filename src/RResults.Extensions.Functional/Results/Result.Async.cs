using System.Runtime.CompilerServices;
using RResults.Results;

namespace RResults.Extensions.Functional.Results;

public static partial class Result
{
    /// <summary>Awaits <paramref name="func"/> and turns an exception into an error; cancellation is rethrown.</summary>
    public static ValueTask<Result<T, TError>> TryAsync<T, TError>(
        Func<Task<T>> func,
        Func<Exception, TError> mapException)
        where T : notnull
        where TError : notnull
    {
        Task<T> task;
        try
        {
            task = func();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return new ValueTask<Result<T, TError>>(Result<T, TError>.Error(mapException(exception)));
        }

        return task.IsCompletedSuccessfully
            ? new ValueTask<Result<T, TError>>(Result<T, TError>.Ok(task.Result))
            : TryCore(task, mapException);

        static async ValueTask<Result<T, TError>> TryCore(Task<T> task, Func<Exception, TError> mapException)
        {
            try
            {
                return Result<T, TError>.Ok(await task.ConfigureAwait(false));
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                return Result<T, TError>.Error(mapException(exception));
            }
        }
    }

    /// <summary>Awaits <paramref name="func"/> (a <see cref="ValueTask{TResult}"/>) and turns an exception into an error; cancellation is rethrown.</summary>
    [OverloadResolutionPriority(1)]
    public static ValueTask<Result<T, TError>> TryAsync<T, TError>(
        Func<ValueTask<T>> func,
        Func<Exception, TError> mapException)
        where T : notnull
        where TError : notnull
    {
        ValueTask<T> task;
        try
        {
            task = func();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return new ValueTask<Result<T, TError>>(Result<T, TError>.Error(mapException(exception)));
        }

        return task.IsCompletedSuccessfully
            ? new ValueTask<Result<T, TError>>(Result<T, TError>.Ok(task.Result))
            : TryCore(task, mapException);

        static async ValueTask<Result<T, TError>> TryCore(ValueTask<T> task, Func<Exception, TError> mapException)
        {
            try
            {
                return Result<T, TError>.Ok(await task.ConfigureAwait(false));
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                return Result<T, TError>.Error(mapException(exception));
            }
        }
    }
}
