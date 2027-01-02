using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace RResults.Analyzers;

/// <summary>
/// Reports <c>default(Result&lt;T, TError&gt;)</c>, a <c>default</c> literal typed as a result and <c>new Result&lt;T, TError&gt;()</c>.
/// Such a result is neither Ok nor Err: <c>IsOk</c> and <c>IsError</c> are both false and <c>Match</c> throws.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class DefaultResultAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "RR0004";

    public static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticId,
        title: "Result is not initialized",
        messageFormat: "This '{0}' is neither Ok nor Err, and Match, Map and UnwrapOrThrow throw on it; create it with Ok(...) or Error(...)",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        helpLinkUri: KnownTypes.HelpLink(DiagnosticId),
        description: "A default Result has no case. IsOk and IsError are both false, and most operations throw InvalidOperationException. Create results with Result<T, TError>.Ok, Result<T, TError>.Error or the Ok<T> / Err<TError> cases.");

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

            start.RegisterOperationAction(ctx => Analyze(ctx, types), OperationKind.DefaultValue, OperationKind.ObjectCreation);
        });
    }

    private static void Analyze(OperationAnalysisContext context, KnownTypes types)
    {
        var operation = context.Operation;
        if (operation.IsImplicit || !types.IsResult(operation.Type))
        {
            return;
        }

        if (operation is IObjectCreationOperation { Arguments.Length: > 0 })
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(
            Rule,
            operation.Syntax.GetLocation(),
            operation.Type!.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)));
    }
}
