using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace RResults.Analyzers;

/// <summary>
/// Reports explicit reads of <c>Value</c> on <c>Option&lt;T&gt;</c> and <c>Result&lt;T, TError&gt;</c>.
/// The property exists only to satisfy the union contract and allocates a boxed case on every read.
/// Compiler-generated reads (union pattern matching lowering) are implicit operations and are not reported.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class UnionValueAccessAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "RR0001";

    private const string OptionMetadataName = "RResults.Options.Option`1";
    private const string ResultMetadataName = "RResults.Results.Result`2";
    private const string ValuePropertyName = "Value";

    public static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticId,
        title: "Reading 'Value' on a union boxes",
        messageFormat: "Reading '{0}.Value' allocates a boxed case on every access; use UnwrapOrThrow(), TryGetValue, pattern matching such as 'is Some<T> s' or Match instead",
        category: "Performance",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        helpLinkUri: KnownTypes.HelpLink(DiagnosticId),
        description: "The 'Value' property is required by the union contract and returns the current case as a new boxed object. Prefer the non-allocating APIs.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(static start =>
        {
            var option = start.Compilation.GetTypeByMetadataName(OptionMetadataName);
            var result = start.Compilation.GetTypeByMetadataName(ResultMetadataName);
            if (option is null && result is null)
            {
                return;
            }

            start.RegisterOperationAction(ctx => AnalyzePropertyReference(ctx, option, result), OperationKind.PropertyReference);
        });
    }

    private static void AnalyzePropertyReference(OperationAnalysisContext context, INamedTypeSymbol? option, INamedTypeSymbol? result)
    {
        var operation = (IPropertyReferenceOperation)context.Operation;
        if (operation.IsImplicit)
        {
            return;
        }

        var property = operation.Property;
        if (property.Name != ValuePropertyName || property.IsStatic)
        {
            return;
        }

        var containingType = property.ContainingType.OriginalDefinition;
        if (!SymbolEqualityComparer.Default.Equals(containingType, option)
            && !SymbolEqualityComparer.Default.Equals(containingType, result))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(
            Rule,
            operation.Syntax.GetLocation(),
            property.ContainingType.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)));
    }
}
