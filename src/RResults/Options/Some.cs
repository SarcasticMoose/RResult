namespace RResults.Options;

/// <summary>The <c>Some</c> case of <see cref="Option{T}"/>.</summary>
public readonly record struct Some<T>(T Value);
