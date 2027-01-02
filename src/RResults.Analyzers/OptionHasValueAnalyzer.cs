using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace RResults.Analyzers;

/// <summary>
/// Reports explicit reads of <c>HasValue</c> on <c>Option&lt;T&gt;</c>. The property exists for the union contract
/// and is always <c>true</c>, because <c>None</c> is a valid case; it does not mean "is Some" like <c>Nullable&lt;T&gt;.HasValue</c>.
/// Compiler-generated reads (union pattern matching lowering) are implicit operations and are not reported.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class OptionHasValueAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "RR0003";

    public static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticId,
        title: "'Option.HasValue' is always true",
        messageFormat: "'{0}.HasValue' is always true, also for None; use 'IsSome' or 'IsNone' instead",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        helpLinkUri: KnownTypes.HelpLink(DiagnosticId),
        description: "The 'HasValue' property is required by the union contract and reports whether the option holds a case. None is a valid case, so it is always true. Unlike Nullable<T>.HasValue it does not tell whether a value is present.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(static start =>
        {
            var types = KnownTypes.Create(start.Compilation);
            if (types.Option is null)
            {
                return;
            }

            start.RegisterOperationAction(ctx => AnalyzePropertyReference(ctx, types), OperationKind.PropertyReference);
        });
    }

    private static void AnalyzePropertyReference(OperationAnalysisContext context, KnownTypes types)
    {
        var operation = (IPropertyReferenceOperation)context.Operation;
        if (operation.IsImplicit)
        {
            return;
        }

        var property = operation.Property;
        if (property.Name != "HasValue" || property.IsStatic || !types.IsOption(property.ContainingType))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(
            Rule,
            operation.Syntax.GetLocation(),
            property.ContainingType.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)));
    }
}
