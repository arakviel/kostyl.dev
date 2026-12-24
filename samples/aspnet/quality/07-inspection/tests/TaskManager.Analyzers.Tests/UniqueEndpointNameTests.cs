using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using Xunit;

namespace TaskManager.Analyzers.Tests;

public class UniqueEndpointNameTests
{
    [Fact]
    public async Task SecondUseOfNameIsReported()
    {
        var test = new CSharpAnalyzerTest<UniqueEndpointNameAnalyzer, DefaultVerifier>
        {
            TestCode = """
                Run("GetTasks");

                static void Run(string name)
                {
                    var app = new App();
                    app.WithName("GetTasks").WithName({|TM0002:"GetTasks"|});
                }

                class App
                {
                    public App WithName(string name) => this;
                }
                """,
            TestState = { OutputKind = Microsoft.CodeAnalysis.OutputKind.ConsoleApplication },
        };

        await test.RunAsync(TestContext.Current.CancellationToken);
    }
}
