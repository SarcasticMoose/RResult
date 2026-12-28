namespace RResults.Extensions.Functional.Results;

internal static class ResultGuard
{
    public static InvalidOperationException NotInitialized() => new("Result is not initialized");
}
