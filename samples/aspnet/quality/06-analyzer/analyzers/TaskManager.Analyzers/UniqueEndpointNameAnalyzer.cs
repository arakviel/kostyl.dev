using System.Collections.Concurrent;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace TaskManager.Analyzers;

/// <summary>TM0002: імена endpoint-ів не повторюються в межах проєкту.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class UniqueEndpointNameAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: "TM0002",
        title: "Повторене ім'я endpoint-а",
        messageFormat: "Ім'я endpoint-а \"{0}\" вже використане",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        // повідомлення з'являється після перегляду всієї компіляції
        customTags: WellKnownDiagnosticTags.CompilationEnd
    );

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            // вузли аналізуються паралельно, тому потокобезпечна колекція
            var names = new ConcurrentBag<LiteralExpressionSyntax>();

            start.RegisterSyntaxNodeAction(
                node =>
                {
                    if (NameArgument((InvocationExpressionSyntax)node.Node) is { } name)
                    {
                        names.Add(name);
                    }
                },
                SyntaxKind.InvocationExpression
            );

            start.RegisterCompilationEndAction(end =>
            {
                var duplicates = names
                    .GroupBy(name => name.Token.ValueText, StringComparer.Ordinal)
                    .SelectMany(group =>
                        group
                            .OrderBy(name => name.SyntaxTree.FilePath, StringComparer.Ordinal)
                            .ThenBy(name => name.SpanStart)
                            .Skip(1)
                    );

                foreach (var name in duplicates)
                {
                    end.ReportDiagnostic(
                        Diagnostic.Create(Rule, name.GetLocation(), name.Token.ValueText)
                    );
                }
            });
        });
    }

    private static LiteralExpressionSyntax? NameArgument(InvocationExpressionSyntax call)
    {
        // рядковий літерал з виклику WithName("...") або null
        var isWithName =
            call.Expression is MemberAccessExpressionSyntax member
            && string.Equals(member.Name.Identifier.Text, "WithName", StringComparison.Ordinal)
            && call.ArgumentList.Arguments.Count == 1;

        return isWithName
            ? call.ArgumentList.Arguments[0].Expression as LiteralExpressionSyntax
            : null;
    }
}
