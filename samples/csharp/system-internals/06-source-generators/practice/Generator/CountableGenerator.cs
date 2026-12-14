// Рівень 4. Стала з кількістю властивостей і попередження, коли їх немає
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Generators;

[Generator]
public class CountableGenerator : IIncrementalGenerator
{
    private const string Attribute = """
        namespace Generators
        {
            internal sealed class CountableAttribute : System.Attribute;
        }
        """;

    private static readonly DiagnosticDescriptor Empty = new(
        "GEN002", "Немає властивостей", "У класі {0} немає властивостей",
        "Generators", DiagnosticSeverity.Warning, isEnabledByDefault: true);

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(output => output.AddSource("CountableAttribute.g.cs", Attribute));

        var classes = context.SyntaxProvider.ForAttributeWithMetadataName(
            "Generators.CountableAttribute",
            predicate: static (node, _) => node is ClassDeclarationSyntax,
            transform: static (found, _) =>
            {
                var type = (INamedTypeSymbol)found.TargetSymbol;
                int count = type.GetMembers().OfType<IPropertySymbol>().Count();

                return (type.Name, Count: count);
            });

        context.RegisterSourceOutput(classes, static (output, info) =>
        {
            if (info.Count == 0)
            {
                output.ReportDiagnostic(Diagnostic.Create(Empty, Location.None, info.Name));
            }

            output.AddSource($"{info.Name}.g.cs", $$"""
                partial class {{info.Name}}
                {
                    public const int PropertyCount = {{info.Count}};
                }
                """);
        });
    }
}
