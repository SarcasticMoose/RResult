using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using RResults.Extensions.Functional.Results;
using RResults.Options;

namespace RResults.Analyzers.Tests;

/// <summary>Compiles a snippet in memory against RResults.dll and RResults.Extensions.Functional.dll and runs one analyzer on it.</summary>
internal static class AnalyzerRunner
{
    private static readonly ImmutableArray<MetadataReference> References = BuildReferences();

    private static ImmutableArray<MetadataReference> BuildReferences()
    {
        var platform = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Where(path => Path.GetFileName(path).StartsWith("System.", StringComparison.Ordinal)
                           || Path.GetFileName(path) is "mscorlib.dll" or "netstandard.dll");

        return platform
            .Append(typeof(Option<>).Assembly.Location)
            .Append(typeof(UnwrapExtensions).Assembly.Location)
            .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
            .ToImmutableArray();
    }

    /// <summary>Runs <typeparamref name="TAnalyzer"/>, with its rules enabled even when they are off by default.</summary>
    public static async Task<ImmutableArray<Diagnostic>> RunAsync<TAnalyzer>(string body)
        where TAnalyzer : DiagnosticAnalyzer, new()
    {
        var source = $$"""
            using System;
            using System.Threading.Tasks;
            using RResults.Options;
            using RResults.Results;
            using RResults.Extensions.Functional.Options;
            using RResults.Extensions.Functional.Results;
            using RResults.Extensions.Functional.Results.Async;

            public static class Snippet
            {
            {{body}}
            }
            """;

        var analyzer = new TAnalyzer();
        var enabled = analyzer.SupportedDiagnostics
            .Where(d => !d.IsEnabledByDefault)
            .ToDictionary(d => d.Id, _ => ReportDiagnostic.Warn);

        var tree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.Latest));
        var compilation = CSharpCompilation.Create(
            "Snippet",
            [tree],
            References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable, specificDiagnosticOptions: enabled));

        var errors = compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
        if (errors.Length > 0)
        {
            throw new InvalidOperationException("Snippet does not compile:\n" + string.Join("\n", errors.Select(e => e.ToString())));
        }

        var analyzers = ImmutableArray.Create<DiagnosticAnalyzer>(analyzer);
        var diagnostics = await compilation.WithAnalyzers(analyzers).GetAnalyzerDiagnosticsAsync();
        return diagnostics;
    }
}
