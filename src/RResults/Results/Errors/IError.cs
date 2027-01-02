namespace RResults.Results.Errors;

/// <summary>An error with a message, named arguments and nested errors.</summary>
public interface IError
{
    /// <summary>What went wrong.</summary>
    string Message { get; }
    /// <summary>Named values that describe the error; empty when there are none.</summary>
    IReadOnlyDictionary<string, object> Arguments { get; }
    /// <summary>The errors that caused this one; empty when there are none.</summary>
    IReadOnlyCollection<IError> Errors { get; }
}