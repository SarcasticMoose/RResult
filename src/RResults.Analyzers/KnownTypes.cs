using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RResults.Analyzers;

/// <summary>The RResults types the analyzers look for, resolved once per compilation.</summary>
internal sealed class KnownTypes
{
    private const string HelpLinkBase = "https://sarcasticmoose.github.io/RResults/docs/analyzers/";

    private const string FunctionalNamespace = "RResults.Extensions.Functional";

    private KnownTypes(Compilation compilation)
    {
        Option = compilation.GetTypeByMetadataName("RResults.Options.Option`1");
        Result = compilation.GetTypeByMetadataName("RResults.Results.Result`2");
        Some = compilation.GetTypeByMetadataName("RResults.Options.Some`1");
        None = compilation.GetTypeByMetadataName("RResults.Options.None");
        Ok = compilation.GetTypeByMetadataName("RResults.Results.Ok`1");
        Err = compilation.GetTypeByMetadataName("RResults.Results.Err`1");
        Task = compilation.GetTypeByMetadataName("System.Threading.Tasks.Task`1");
        ValueTask = compilation.GetTypeByMetadataName("System.Threading.Tasks.ValueTask`1");
    }

    public INamedTypeSymbol? Option { get; }
    public INamedTypeSymbol? Result { get; }
    public INamedTypeSymbol? Some { get; }
    public INamedTypeSymbol? None { get; }
    public INamedTypeSymbol? Ok { get; }
    public INamedTypeSymbol? Err { get; }
    public INamedTypeSymbol? Task { get; }
    public INamedTypeSymbol? ValueTask { get; }

    /// <summary>Whether the compilation references RResults at all.</summary>
    public bool IsAvailable => Option is not null || Result is not null;

    /// <summary>The documentation page of a rule, such as <c>.../analyzers/rr0002</c>.</summary>
    public static string HelpLink(string diagnosticId) => HelpLinkBase + diagnosticId.ToLowerInvariant();

    public static KnownTypes Create(Compilation compilation) => new(compilation);

    public bool IsOption(ITypeSymbol? type) => Is(type, Option);

    public bool IsResult(ITypeSymbol? type) => Is(type, Result);

    /// <summary>Whether <paramref name="type"/> is one of the unions or one of their cases.</summary>
    public bool IsUnionOrCase(ITypeSymbol? type)
        => Is(type, Option) || Is(type, Result) || Is(type, Some) || Is(type, None) || Is(type, Ok) || Is(type, Err);

    /// <summary>Whether <paramref name="type"/> is <c>Task&lt;Result&lt;,&gt;&gt;</c> or <c>ValueTask&lt;Result&lt;,&gt;&gt;</c>.</summary>
    public bool IsTaskOfResult(ITypeSymbol? type)
        => type is INamedTypeSymbol { TypeArguments.Length: 1 } named
           && (Is(named, Task) || Is(named, ValueTask))
           && IsResult(named.TypeArguments[0]);

    /// <summary>Whether <paramref name="method"/> is an extension from RResults.Extensions.Functional.</summary>
    public static bool IsFunctionalExtension(IMethodSymbol method)
    {
        if (!method.IsExtensionMethod && !(method.ReducedFrom?.IsExtensionMethod ?? false))
        {
            return false;
        }

        var ns = (method.ReducedFrom ?? method).ContainingNamespace.ToDisplayString();
        return ns == FunctionalNamespace || ns.StartsWith(FunctionalNamespace + ".", StringComparison.Ordinal);
    }

    /// <summary>The receiver of an instance or extension call.</summary>
    public static IOperation? GetReceiver(IInvocationOperation invocation)
    {
        if (invocation.Instance is not null)
        {
            return invocation.Instance;
        }

        return invocation.TargetMethod.IsExtensionMethod && invocation.Arguments.Length > 0
            ? invocation.Arguments[0].Value
            : null;
    }

    /// <summary>Strips implicit conversions so the operation the user wrote is left.</summary>
    public static IOperation? Unwrap(IOperation? operation)
    {
        while (operation is IConversionOperation conversion)
        {
            operation = conversion.Operand;
        }

        return operation;
    }

    /// <summary>The location of the method name in <c>receiver.Name(...)</c>, or of the whole call.</summary>
    public static Location GetNameLocation(IInvocationOperation invocation)
        => invocation.Syntax is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax member }
            ? member.Name.GetLocation()
            : invocation.Syntax.GetLocation();

    private static bool Is(ITypeSymbol? type, INamedTypeSymbol? expected)
        => expected is not null && SymbolEqualityComparer.Default.Equals(type?.OriginalDefinition, expected);
}
