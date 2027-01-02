using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace RResults.Analyzers;

/// <summary>
/// Reports <c>Option&lt;T&gt;</c> written with a nullable type argument, such as <c>Option&lt;string?&gt;</c> or <c>Option&lt;int?&gt;</c>.
/// The option already models absence and turns <c>null</c> into <c>None</c>, so the nullable annotation only adds a second "empty" state.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NullableOptionTypeAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "RR0006";

    public static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticId,
        title: "Option of a nullable type",
        messageFormat: "'{0}' wraps a nullable type, but Option already turns null into None; use 'Option<{1}>'",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        helpLinkUri: KnownTypes.HelpLink(DiagnosticId),
        description: "Option<T> represents a missing value with None and converts null to None. A nullable type argument suggests a Some that holds null, which cannot exist.");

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

            start.RegisterSyntaxNodeAction(ctx => AnalyzeGenericName(ctx, types), SyntaxKind.GenericName);
        });
    }

    private static void AnalyzeGenericName(SyntaxNodeAnalysisContext context, KnownTypes types)
    {
        var name = (GenericNameSyntax)context.Node;
        if (name.Identifier.ValueText != "Option" || name.TypeArgumentList.Arguments.Count != 1)
        {
            return;
        }

        if (context.SemanticModel.GetSymbolInfo(name, context.CancellationToken).Symbol is not INamedTypeSymbol type
            || !types.IsOption(type))
        {
            return;
        }

        // Option<string?> / Option<int?> are written with '?'; Option<Nullable<int>> only shows up in the symbol.
        string underlying;
        if (name.TypeArgumentList.Arguments[0] is NullableTypeSyntax nullableSyntax)
        {
            underlying = nullableSyntax.ElementType.ToString();
        }
        else if (type.TypeArguments[0] is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable)
        {
            underlying = nullable.TypeArguments[0].ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
        }
        else
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(Rule, name.GetLocation(), name.ToString(), underlying));
    }
}
