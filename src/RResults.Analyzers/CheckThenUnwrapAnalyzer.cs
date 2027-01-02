using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace RResults.Analyzers;

/// <summary>
/// Reports <c>UnwrapOrThrow</c> / <c>Expect</c> inside a branch guarded by <c>IsSome</c> or <c>IsOk</c> on the same variable,
/// and <c>UnwrapErrorOrThrow</c> / <c>ExpectError</c> guarded by <c>IsError</c>. Pattern matching or <c>TryGetValue</c>
/// does the check and the read in one step, without a throwing call.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class CheckThenUnwrapAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "RR0009";

    public static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticId,
        title: "Checked before unwrap",
        messageFormat: "'{0}' is called after checking '{1}'; use pattern matching such as '{2}' or TryGetValue instead",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        helpLinkUri: KnownTypes.HelpLink(DiagnosticId),
        description: "Checking IsSome or IsOk and then calling UnwrapOrThrow or Expect repeats the check inside a call that can throw. Pattern matching or TryGetValue checks the case and gives the value in one step.");

    private static readonly ImmutableDictionary<string, string> ValueUnwraps = new Dictionary<string, string>
    {
        ["UnwrapOrThrow"] = "value",
        ["Expect"] = "value",
        ["UnwrapErrorOrThrow"] = "error",
        ["ExpectError"] = "error",
    }.ToImmutableDictionary();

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
        if (!ValueUnwraps.TryGetValue(method.Name, out var reads))
        {
            return;
        }

        var receiver = KnownTypes.Unwrap(KnownTypes.GetReceiver(invocation));
        var receiverType = receiver?.Type;
        string guard;
        string pattern;
        if (types.IsOption(receiverType) && reads == "value")
        {
            guard = "IsSome";
            pattern = $"is Some<{Display(((INamedTypeSymbol)receiverType!).TypeArguments[0])}> some";
        }
        else if (types.IsResult(receiverType))
        {
            var arguments = ((INamedTypeSymbol)receiverType!).TypeArguments;
            guard = reads == "value" ? "IsOk" : "IsError";
            pattern = reads == "value" ? $"is Ok<{Display(arguments[0])}> ok" : $"is Err<{Display(arguments[1])}> err";
        }
        else
        {
            return;
        }

        var variable = GetVariable(receiver);
        if (variable is null || !IsGuarded(invocation, variable, guard))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(
            Rule,
            KnownTypes.GetNameLocation(invocation),
            method.Name,
            $"{variable.Name}.{guard}",
            $"{variable.Name} {pattern}"));
    }

    /// <summary>Walks up to an <c>if</c> or <c>?:</c> whose true branch contains the call and whose condition checks <paramref name="guard"/>.</summary>
    private static bool IsGuarded(IOperation operation, ISymbol variable, string guard)
    {
        var current = operation;
        for (var parent = operation.Parent; parent is not null; current = parent, parent = parent.Parent)
        {
            if (parent is IConditionalOperation conditional
                && ReferenceEquals(conditional.WhenTrue, current)
                && ConditionChecks(conditional.Condition, variable, guard))
            {
                return true;
            }

            if (parent is IAnonymousFunctionOperation or ILocalFunctionOperation)
            {
                return false;
            }
        }

        return false;
    }

    private static bool ConditionChecks(IOperation condition, ISymbol variable, string guard)
    {
        condition = KnownTypes.Unwrap(condition)!;
        return condition switch
        {
            IPropertyReferenceOperation property => property.Property.Name == guard
                                                    && SymbolEqualityComparer.Default.Equals(GetVariable(KnownTypes.Unwrap(property.Instance)), variable),
            IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } and =>
                ConditionChecks(and.LeftOperand, variable, guard) || ConditionChecks(and.RightOperand, variable, guard),
            _ => false,
        };
    }

    /// <summary>The local, parameter or field the operation reads, if it is a plain variable read.</summary>
    private static ISymbol? GetVariable(IOperation? operation) => operation switch
    {
        ILocalReferenceOperation local => local.Local,
        IParameterReferenceOperation parameter => parameter.Parameter,
        IFieldReferenceOperation { Instance: null or IInstanceReferenceOperation } field => field.Field,
        _ => null,
    };

    private static string Display(ITypeSymbol type) => type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
}
