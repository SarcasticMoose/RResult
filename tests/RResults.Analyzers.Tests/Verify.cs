using Microsoft.CodeAnalysis.Diagnostics;

namespace RResults.Analyzers.Tests;

/// <summary>Assertions shared by the analyzer tests.</summary>
internal static class Verify<TAnalyzer>
    where TAnalyzer : DiagnosticAnalyzer, new()
{
    /// <summary>Asserts <paramref name="count"/> diagnostics, each containing <paramref name="messagePart"/> when given.</summary>
    public static async Task Flagged(string body, string? messagePart = null, int count = 1)
    {
        var diagnostics = await AnalyzerRunner.RunAsync<TAnalyzer>(body);
        var id = new TAnalyzer().SupportedDiagnostics[0].Id;

        await Assert.That(diagnostics.Length).IsEqualTo(count);
        foreach (var diagnostic in diagnostics)
        {
            await Assert.That(diagnostic.Id).IsEqualTo(id);
            if (messagePart is not null)
            {
                await Assert.That(diagnostic.GetMessage()).Contains(messagePart);
            }
        }
    }

    public static async Task Clean(string body)
    {
        var diagnostics = await AnalyzerRunner.RunAsync<TAnalyzer>(body);
        await Assert.That(diagnostics.Length).IsEqualTo(0);
    }
}
