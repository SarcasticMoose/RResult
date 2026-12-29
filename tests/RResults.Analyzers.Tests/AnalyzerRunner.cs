using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using RResults.Extensions.Functional.Results;
using RResults.Options;

namespace RResults.Analyzers.Tests;

/// <summary>Compiles a snippet in memory against RResults.dll and RResults.Extensions.Functional.dll and runs <see cref="UnionValueAccessAnalyzer"/> on it.</summary>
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

    public static async Task<ImmutableArray<Diagnostic>> RunAsync(string body)
    {
        var source = $$"""
            using System;
            using RResults.Options;
            using RResults.Results;
            using RResults.Extensions.Functional.Results;

            public static class Snippet
            {
            {{body}}
            }
            """;

        var tree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.Preview));
        var compilation = CSharpCompilation.Create(
            "Snippet",
            [tree],
            References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

        var errors = compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
        if (errors.Length > 0)
        {
            throw new InvalidOperationException("Snippet does not compile:\n" + string.Join("\n", errors.Select(e => e.ToString())));
        }

        var analyzers = ImmutableArray.Create<DiagnosticAnalyzer>(new UnionValueAccessAnalyzer());
        var diagnostics = await compilation.WithAnalyzers(analyzers).GetAnalyzerDiagnosticsAsync();
        return diagnostics;
    }
}
