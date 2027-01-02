using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace RResults.Analyzers;

/// <summary>
/// Reports every call that throws when the case is wrong: <c>UnwrapOrThrow</c>, <c>Expect</c>, <c>UnwrapErrorOrThrow</c> and <c>ExpectError</c>.
/// Off by default; the RResults package turns it on as an error for Release builds (buildTransitive/RResults.targets).
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class UnwrapUsageAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "RR0010";

    public static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticId,
        title: "Throwing unwrap",
        messageFormat: "'{0}' throws when '{1}' is {2}; handle both cases with pattern matching, Match, UnwrapOr or UnwrapOrElse",
        category: "Reliability",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: false,
        helpLinkUri: KnownTypes.HelpLink(DiagnosticId),
        description: "UnwrapOrThrow, Expect, UnwrapErrorOrThrow and ExpectError turn an expected failure into an exception. Teams that keep exceptions out of production code can enable this rule to find them.");

    private static readonly ImmutableHashSet<string> ThrowingMethods =
        ImmutableHashSet.Create("UnwrapOrThrow", "Expect", "UnwrapErrorOrThrow", "ExpectError");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(static start =>
        {
            var types = KnownTypes.Create(start.Compilation);
            if (!types.IsAvailable)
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
        if (!ThrowingMethods.Contains(method.Name))
        {
            return;
        }

        var receiverType = KnownTypes.Unwrap(KnownTypes.GetReceiver(invocation))?.Type;
        string failingCase;
        if (types.IsOption(receiverType))
        {
            failingCase = "None";
        }
        else if (types.IsResult(receiverType))
        {
            failingCase = method.Name.Contains("Error") ? "Ok" : "Err";
        }
        else
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(
            Rule,
            KnownTypes.GetNameLocation(invocation),
            method.Name,
            receiverType!.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat),
            failingCase));
    }
}
