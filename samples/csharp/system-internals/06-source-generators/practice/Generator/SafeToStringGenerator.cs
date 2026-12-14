// Рівень 2. ToString, що пропускає властивості з [Hidden]
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Generators;

[Generator]
public class SafeToStringGenerator : IIncrementalGenerator
{
    private const string Attributes = """
        namespace Generators
        {
            internal sealed class SafeToStringAttribute : System.Attribute;

            internal sealed class HiddenAttribute : System.Attribute;
        }
        """;

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(output => output.AddSource("Attributes.g.cs", Attributes));

        var classes = context.SyntaxProvider.ForAttributeWithMetadataName(
            "Generators.SafeToStringAttribute",
            predicate: static (node, _) => node is ClassDeclarationSyntax,
            transform: static (found, _) =>
            {
                var type = (INamedTypeSymbol)found.TargetSymbol;

                var parts = type.GetMembers()
                    .OfType<IPropertySymbol>()
                    .Where(p => p.DeclaredAccessibility == Accessibility.Public)
                    .Where(p => !p.GetAttributes().Any(a => a.AttributeClass?.Name == "HiddenAttribute"))
                    .Select(p => $"{p.Name} = {{{p.Name}}}");

                return (type.Name, Text: string.Join(", ", parts));
            });

        context.RegisterSourceOutput(classes, static (output, info) => output.AddSource($"{info.Name}.g.cs", $$"""
            partial class {{info.Name}}
            {
                public override string ToString() => $"{{info.Text}}";
            }
            """));
    }
}
