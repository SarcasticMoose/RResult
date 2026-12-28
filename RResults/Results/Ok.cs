namespace RResults.Results;

/// <summary>The success case of <see cref="Result{T, TError}"/>.</summary>
public readonly record struct Ok<T>(T Value);
