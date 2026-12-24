using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace TaskManager.Analyzers;

/// <summary>TM0001: кожен endpoint Minimal API має ім'я, задане через WithName.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class EndpointNameAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "TM0001";

    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticId,
        title: "Endpoint без імені",
        messageFormat: "Endpoint {0} \"{1}\" не має імені: додайте .WithName(...)",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "Ім'я endpoint-а стає operationId в OpenAPI-документі.",
        helpLinkUri: "https://kostyl.dev/csharp/aspnet/quality/custom-analyzer"
    );

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            var mapExtensions = start.Compilation.GetTypeByMetadataName(
                "Microsoft.AspNetCore.Builder.EndpointRouteBuilderExtensions"
            );

            // проєкт без ASP.NET Core: перевіряти нічого
            if (mapExtensions is not null)
            {
                start.RegisterSyntaxNodeAction(
                    node => Analyze(node, mapExtensions),
                    SyntaxKind.InvocationExpression
                );
            }
        });
    }

    private static void Analyze(SyntaxNodeAnalysisContext context, INamedTypeSymbol mapExtensions)
    {
        var invocation = (InvocationExpressionSyntax)context.Node;

        // спочатку дешеві перевірки синтаксису, потім запит до семантичної моделі
        if (
            invocation.Expression is not MemberAccessExpressionSyntax member
            || HttpMethod(member.Name.Identifier.Text) is not { } verb
            || HasName(invocation)
        )
        {
            return;
        }

        var symbol = context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken);
        if (!SymbolEqualityComparer.Default.Equals(symbol.Symbol?.ContainingType, mapExtensions))
        {
            return;
        }

        var route = invocation.ArgumentList.Arguments.FirstOrDefault()?.Expression
            is LiteralExpressionSyntax literal
            ? literal.Token.ValueText
            : "?";

        context.ReportDiagnostic(Diagnostic.Create(Rule, member.Name.GetLocation(), verb, route));
    }

    private static string? HttpMethod(string methodName) =>
        methodName switch
        {
            "MapGet" => "GET",
            "MapPost" => "POST",
            "MapPut" => "PUT",
            "MapDelete" => "DELETE",
            "MapPatch" => "PATCH",
            _ => null,
        };

    private static bool HasName(InvocationExpressionSyntax invocation)
    {
        // іде ланцюжком викликів: app.MapGet(...).WithTags(...).WithName(...)
        SyntaxNode current = invocation;
        while (
            current.Parent is MemberAccessExpressionSyntax access
            && access.Parent is InvocationExpressionSyntax outer
        )
        {
            if (string.Equals(access.Name.Identifier.Text, "WithName", StringComparison.Ordinal))
            {
                return true;
            }

            current = outer;
        }

        return false;
    }
}
