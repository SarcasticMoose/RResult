using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace RResults.Analyzers;

/// <summary>
/// Reports <c>Map</c> / <c>MapAsync</c> whose mapping returns a <c>Result</c> with the same error type.
/// That builds a nested <c>Result&lt;Result&lt;T, TError&gt;, TError&gt;</c>; <c>AndThen</c> chains the call instead.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MapReturningResultAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "RR0007";

    public static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticId,
        title: "Use AndThen instead of Map returning a Result",
        messageFormat: "The mapping passed to '{0}' returns a Result, which nests it as '{1}'; use '{2}' instead",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        helpLinkUri: KnownTypes.HelpLink(DiagnosticId),
        description: "Map wraps the value the mapping returns in Ok. When the mapping can fail and returns a Result itself, the outcome is a Result of a Result that needs Flatten. AndThen chains the fallible call directly.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(static start =>
        {
            var types = KnownTypes.Create(start.Compilation);
            if (types.Result is null)
            {
                return;
            }

            start.RegisterOperationAction(ctx => AnalyzeInvocation(ctx, types), OperationKind.Invocation);
        });
    }

    private static void AnalyzeInvocation(OperationAnalysisContext context, KnownTypes types)
    {
        var invocation = (IInvocationOperation)context.Operation;
        var method = invocation.TargetMethod;
        if (method.Name is not ("Map" or "MapAsync") || !KnownTypes.IsFunctionalExtension(method))
        {
            return;
        }

        var newType = TypeArgument(method, "TNew");
        var errorType = TypeArgument(method, "TError");
        if (newType is not INamedTypeSymbol inner || !types.IsResult(inner) || errorType is null)
        {
            return;
        }

        // Result<Result<U, F>, E> with F != E cannot be chained with AndThen.
        if (!SymbolEqualityComparer.Default.Equals(inner.TypeArguments[1], errorType))
        {
            return;
        }

        var nested = $"Result<{Display(inner)}, {Display(errorType)}>";
        var replacement = method.Name == "Map" ? "AndThen" : "AndThenAsync";
        context.ReportDiagnostic(Diagnostic.Create(Rule, KnownTypes.GetNameLocation(invocation), method.Name, nested, replacement));
    }

    private static ITypeSymbol? TypeArgument(IMethodSymbol method, string name)
    {
        for (var i = 0; i < method.TypeParameters.Length; i++)
        {
            if (method.TypeParameters[i].Name == name)
            {
                return method.TypeArguments[i];
            }
        }

        return null;
    }

    private static string Display(ITypeSymbol type) => type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
}
