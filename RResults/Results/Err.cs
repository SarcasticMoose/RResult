namespace RResults.Results;

/// <summary>The failure case of <see cref="Result{T, TError}"/>.</summary>
public readonly record struct Err<TError>(TError Error);
