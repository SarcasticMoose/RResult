using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace RResults.Analyzers;

/// <summary>
/// Reports <c>UnwrapOr</c>, <c>OkOr</c>, <c>MapOr</c>, <c>Or</c> and <c>And</c> given a call, an allocation or an interpolated string.
/// The argument is evaluated even when it is not used; the <c>...Else</c> / <c>AndThen</c> variant takes a lambda that runs only when needed.
/// Literals, variables, member reads and the union factories (<c>Ok</c>, <c>Error</c>, <c>Some</c>) with such arguments are cheap and not reported.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class EagerArgumentAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "RR0008";

    public static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticId,
        title: "Argument is evaluated eagerly",
        messageFormat: "The argument of '{0}' is evaluated even when it is not used; use '{1}' with a lambda",
        category: "Performance",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        helpLinkUri: KnownTypes.HelpLink(DiagnosticId),
        description: "Arguments are evaluated before the call, so a method call or allocation passed to UnwrapOr, OkOr, MapOr, Or or And runs even on the path that ignores it. The lazy variant takes a function and calls it only when the value is needed.");

    /// <summary>Eager method, the parameter holding the eager value, and its lazy replacement.</summary>
    private static readonly ImmutableDictionary<string, (string Parameter, string Lazy)> EagerMethods =
        new Dictionary<string, (string, string)>
        {
            ["UnwrapOr"] = ("defaultValue", "UnwrapOrElse"),
            ["UnwrapOrAsync"] = ("defaultValue", "UnwrapOrElseAsync"),
            ["OkOr"] = ("error", "OkOrElse"),
            ["MapOr"] = ("defaultValue", "MapOrElse"),
            ["Or"] = ("other", "OrElse"),
            ["And"] = ("other", "AndThen"),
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
        if (!EagerMethods.TryGetValue(method.Name, out var eager) || !KnownTypes.IsFunctionalExtension(method))
        {
            return;
        }

        foreach (var argument in invocation.Arguments)
        {
            if (argument.Parameter?.Name != eager.Parameter || argument.IsImplicit)
            {
                continue;
            }

            if (!IsCheap(argument.Value, types))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rule, argument.Syntax.GetLocation(), method.Name, eager.Lazy));
            }
        }
    }

    private static bool IsCheap(IOperation? operation, KnownTypes types)
    {
        operation = KnownTypes.Unwrap(operation);
        if (operation is null || operation.ConstantValue.HasValue)
        {
            return true;
        }

        switch (operation)
        {
            case ILiteralOperation:
            case ILocalReferenceOperation:
            case IParameterReferenceOperation:
            case IFieldReferenceOperation:
            case IPropertyReferenceOperation:
            case IDefaultValueOperation:
            case IInstanceReferenceOperation:
            case ITypeOfOperation:
            case INameOfOperation:
                return true;

            // Result<T, E>.Ok(x), Result<T, E>.Error(x), Option<T>.Some(x): cheap when x is.
            case IInvocationOperation call when call.TargetMethod.IsStatic && types.IsUnionOrCase(call.TargetMethod.ContainingType):
                return call.Arguments.All(a => IsCheap(a.Value, types));

            // new Ok<T>(x), new Err<E>(x), new Some<T>(x), new None(): cheap when x is.
            case IObjectCreationOperation creation when types.IsUnionOrCase(creation.Type):
                return creation.Arguments.All(a => IsCheap(a.Value, types));

            default:
                return false;
        }
    }
}
