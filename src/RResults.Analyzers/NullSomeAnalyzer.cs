using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace RResults.Analyzers;

/// <summary>
/// Reports <c>Option&lt;T&gt;.Some(null)</c> and <c>new Some&lt;T&gt;(null)</c>. The option turns <c>null</c> into <c>None</c>,
/// so the call never creates <c>Some</c>.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NullSomeAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "RR0005";

    public static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticId,
        title: "Some(null) creates None",
        messageFormat: "'{0}' is given null, which Option turns into None; use 'Option<{1}>.None' instead",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        helpLinkUri: KnownTypes.HelpLink(DiagnosticId),
        description: "Option<T> treats a null value as None. Passing null or default of a nullable type to Some never produces Some, so the code does not do what it says.");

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

            start.RegisterOperationAction(ctx => AnalyzeInvocation(ctx, types), OperationKind.Invocation);
            start.RegisterOperationAction(ctx => AnalyzeObjectCreation(ctx, types), OperationKind.ObjectCreation);
        });
    }

    private static void AnalyzeInvocation(OperationAnalysisContext context, KnownTypes types)
    {
        var invocation = (IInvocationOperation)context.Operation;
        var method = invocation.TargetMethod;
        if (method.Name != "Some" || !method.IsStatic || !types.IsOption(method.ContainingType) || invocation.Arguments.Length != 1)
        {
            return;
        }

        Report(context, invocation.Arguments[0].Value, "Some", method.ContainingType.TypeArguments[0]);
    }

    private static void AnalyzeObjectCreation(OperationAnalysisContext context, KnownTypes types)
    {
        var creation = (IObjectCreationOperation)context.Operation;
        if (creation.Type is not INamedTypeSymbol type || creation.Arguments.Length != 1)
        {
            return;
        }

        if (SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, types.Some))
        {
            Report(context, creation.Arguments[0].Value, $"new Some<{Display(type.TypeArguments[0])}>", type.TypeArguments[0]);
        }
    }

    private static void Report(OperationAnalysisContext context, IOperation argument, string call, ITypeSymbol valueType)
    {
        if (!IsNull(argument))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(Rule, argument.Syntax.GetLocation(), call, Display(valueType)));
    }

    private static bool IsNull(IOperation argument)
    {
        // null, default, default(T) of a nullable type: all constant null, or a default of Nullable<T>.
        if (argument.ConstantValue is { HasValue: true, Value: null })
        {
            return true;
        }

        return KnownTypes.Unwrap(argument) is IDefaultValueOperation { Type: { } type }
               && (type.IsReferenceType || type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T);
    }

    private static string Display(ITypeSymbol type) => type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
}
