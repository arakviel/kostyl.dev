// Рівень 3. Метод ToText для enum без рефлексії
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Generators;

[Generator]
public class EnumTextGenerator : IIncrementalGenerator
{
    private const string Attribute = """
        namespace Generators
        {
            internal sealed class EnumTextAttribute : System.Attribute;
        }
        """;

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(output => output.AddSource("EnumTextAttribute.g.cs", Attribute));

        var enums = context.SyntaxProvider.ForAttributeWithMetadataName(
            "Generators.EnumTextAttribute",
            predicate: static (node, _) => node is EnumDeclarationSyntax,
            transform: static (found, _) =>
            {
                var type = (INamedTypeSymbol)found.TargetSymbol;

                var arms = type.GetMembers()
                    .OfType<IFieldSymbol>()
                    .Select(f => $"        {type.Name}.{f.Name} => \"{f.Name}\",\n");

                return (type.Name, Arms: string.Concat(arms));
            });

        context.RegisterSourceOutput(enums, static (output, info) => output.AddSource($"{info.Name}.g.cs", $$"""
            static class {{info.Name}}Extensions
            {
                public static string ToText(this {{info.Name}} value) => value switch
                {
            {{info.Arms}}        _ => ((int)value).ToString()
                };
            }
            """));
    }
}
