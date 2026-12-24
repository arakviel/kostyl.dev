using System.Collections.Immutable;
using System.Composition;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace TaskManager.Analyzers.CodeFixes;

/// <summary>Виправлення TM0001: дописує .WithName з ім'ям, складеним із методу та маршруту.</summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(EndpointNameCodeFix))]
[Shared]
public sealed class EndpointNameCodeFix : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds =>
        [EndpointNameAnalyzer.DiagnosticId];

    /// <summary>Дозволяє "Fix all": виправити всі такі зауваження одним кліком.</summary>
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken);
        var invocation = root
            ?.FindNode(context.Span)
            .FirstAncestorOrSelf<InvocationExpressionSyntax>();

        if (invocation?.Expression is not MemberAccessExpressionSyntax member)
        {
            return;
        }

        var name = BuildName(member, invocation);
        context.RegisterCodeFix(
            CodeAction.Create(
                title: $"Додати .WithName(\"{name}\")",
                createChangedDocument: _ =>
                    Task.FromResult(AddName(context.Document, root!, invocation, name)),
                equivalenceKey: "AddWithName"
            ),
            context.Diagnostics
        );
    }

    private static Document AddName(
        Document document,
        SyntaxNode root,
        InvocationExpressionSyntax invocation,
        string name
    )
    {
        // invocation.WithName("name")
        var withName = InvocationExpression(
                MemberAccessExpression(
                    SyntaxKind.SimpleMemberAccessExpression,
                    invocation.WithoutTrivia(),
                    IdentifierName("WithName")
                ),
                ArgumentList(
                    SingletonSeparatedList(
                        Argument(
                            LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(name))
                        )
                    )
                )
            )
            .WithTriviaFrom(invocation);

        return document.WithSyntaxRoot(root.ReplaceNode(invocation, withName));
    }

    private static string BuildName(
        MemberAccessExpressionSyntax member,
        InvocationExpressionSyntax invocation
    )
    {
        // tasks.MapGet("/{id:int}/assignee") дає "GetTasksByIdAssignee"
        var name = new StringBuilder(member.Name.Identifier.Text.Substring("Map".Length));

        // ім'я групи (tasks) входить у назву; app та builder нічого не означають
        if (
            member.Expression is IdentifierNameSyntax
            {
                Identifier.Text: not ("app" or "builder" or "endpoints")
            } receiver
        )
        {
            AppendPascalCase(name, receiver.Identifier.Text);
        }

        if (
            invocation.ArgumentList.Arguments.FirstOrDefault()?.Expression
            is LiteralExpressionSyntax route
        )
        {
            foreach (var segment in route.Token.ValueText.Split('/'))
            {
                if (segment.StartsWith("{", StringComparison.Ordinal))
                {
                    name.Append("By");
                    AppendPascalCase(name, segment.Trim('{', '}').Split(':')[0]);
                }
                else
                {
                    AppendPascalCase(name, segment);
                }
            }
        }

        return name.ToString();
    }

    private static void AppendPascalCase(StringBuilder name, string text)
    {
        var upper = true;
        foreach (var symbol in text)
        {
            if (!char.IsLetterOrDigit(symbol))
            {
                upper = true;
                continue;
            }

            name.Append(upper ? char.ToUpperInvariant(symbol) : symbol);
            upper = false;
        }
    }
}
