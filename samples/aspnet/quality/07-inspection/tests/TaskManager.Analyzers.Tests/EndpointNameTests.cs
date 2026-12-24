using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using TaskManager.Analyzers.CodeFixes;
using Xunit;
using Verify = Microsoft.CodeAnalysis.CSharp.Testing.CSharpAnalyzerVerifier<
    TaskManager.Analyzers.EndpointNameAnalyzer,
    Microsoft.CodeAnalysis.Testing.DefaultVerifier
>;

namespace TaskManager.Analyzers.Tests;

public class EndpointNameTests
{
    [Fact]
    public async Task EndpointWithoutNameIsReported()
    {
        var test = Analyzer(
            """
            app.MapGroup("/tasks").{|#0:MapGet|}("/", () => "ok").WithTags("tasks");
            """
        );
        test.ExpectedDiagnostics.Add(Verify.Diagnostic().WithLocation(0).WithArguments("GET", "/"));

        await test.RunAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task EndpointWithNameIsAccepted()
    {
        var test = Analyzer(
            """
            app.MapGet("/tasks", () => "ok").WithTags("tasks").WithName("GetTasks");
            """
        );

        await test.RunAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task CodeFixAddsName()
    {
        var test = new CSharpCodeFixTest<EndpointNameAnalyzer, EndpointNameCodeFix, DefaultVerifier>
        {
            TestCode = Wrap(
                """
                var tasks = app.MapGroup("/tasks");
                tasks.{|TM0001:MapGet|}("/{id:int}/assignee", (int id) => id);
                """
            ),
            FixedCode = Wrap(
                """
                var tasks = app.MapGroup("/tasks");
                tasks.MapGet("/{id:int}/assignee", (int id) => id).WithName("GetTasksByIdAssignee");
                """
            ),
            ReferenceAssemblies = AspNet,
        };

        await test.RunAsync(TestContext.Current.CancellationToken);
    }

    /// <summary>Еталонні збірки .NET та ASP.NET Core, з якими компілюється код тесту.</summary>
    private static ReferenceAssemblies AspNet =>
        ReferenceAssemblies.Net.Net100.AddPackages([
            new PackageIdentity("Microsoft.AspNetCore.App.Ref", "10.0.12"),
        ]);

    private static CSharpAnalyzerTest<EndpointNameAnalyzer, DefaultVerifier> Analyzer(
        string body
    ) => new() { TestCode = Wrap(body), ReferenceAssemblies = AspNet };

    private static string Wrap(string body) => $$"""
        using Microsoft.AspNetCore.Builder;
        using Microsoft.AspNetCore.Http;

        public static class Endpoints
        {
            public static void Map(WebApplication app)
            {
                {{body}}
            }
        }
        """;
}
