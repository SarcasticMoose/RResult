using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace RResults.Analyzers;

/// <summary>
/// Reports calls whose <c>Result&lt;T, TError&gt;</c> (or task of one) is thrown away, so a failure goes unnoticed.
/// An explicit discard (<c>_ = Save();</c>) and <c>Inspect*</c> on a variable (<c>res.Inspect(log);</c>) are not reported.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class UnusedResultAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "RR0002";

    public static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticId,
        title: "Result is ignored",
        messageFormat: "The result of '{0}' is ignored, so a failure goes unnoticed; handle it or discard it explicitly with '_ = ...'",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        helpLinkUri: KnownTypes.HelpLink(DiagnosticId),
        description: "A Result carries the error of the call. Dropping it loses the error silently. Handle the result, or assign it to '_' to show the error is ignored on purpose.");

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

            start.RegisterOperationAction(ctx => AnalyzeExpressionStatement(ctx, types), OperationKind.ExpressionStatement);
        });
    }

    private static void AnalyzeExpressionStatement(OperationAnalysisContext context, KnownTypes types)
    {
        var statement = (IExpressionStatementOperation)context.Operation;
        var expression = statement.Operation;

        var invocation = expression switch
        {
            IInvocationOperation call => call,
            IAwaitOperation { Operation: IInvocationOperation call } => call,
            _ => null,
        };

        if (invocation is null || expression.IsImplicit)
        {
            return;
        }

        var type = expression.Type;
        if (!types.IsResult(type) && !types.IsTaskOfResult(type))
        {
            return;
        }

        // await Save().ConfigureAwait(false): name the call that produced the result.
        if (invocation is { TargetMethod.Name: "ConfigureAwait", Instance: IInvocationOperation inner })
        {
            invocation = inner;
        }

        // res.Inspect(log); returns res unchanged, and the caller still holds it in the variable.
        if (invocation.TargetMethod.Name.StartsWith("Inspect", StringComparison.Ordinal)
            && KnownTypes.Unwrap(KnownTypes.GetReceiver(invocation)) is ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation)
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(
            Rule,
            expression.Syntax.GetLocation(),
            invocation.TargetMethod.Name));
    }
}
