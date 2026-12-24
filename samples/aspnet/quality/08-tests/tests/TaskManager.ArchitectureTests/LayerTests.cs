using ArchUnitNET.Loader;
using ArchUnitNET.xUnitV3;
using TaskManager.Domain;
using TaskManager.Infrastructure;
using Xunit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using Architecture = ArchUnitNET.Domain.Architecture;

namespace TaskManager.ArchitectureTests;

public class LayerTests
{
    /// <summary>Збірки читаються один раз на всі тести.</summary>
    private static readonly Architecture Solution = new ArchLoader()
        .LoadAssemblies(
            typeof(TaskItem).Assembly,
            typeof(AppDbContext).Assembly,
            typeof(Program).Assembly
        )
        .Build();

    [Fact]
    public void DomainDoesNotDependOnOtherProjects()
    {
        Types()
            .That()
            .ResideInNamespace("TaskManager.Domain")
            .Should()
            .NotDependOnAny(
                Types().That().ResideInNamespaceMatching(@"^TaskManager\.(Infrastructure|Api)")
            )
            .Check(Solution);
    }

    [Fact]
    public void DomainDoesNotDependOnEntityFramework()
    {
        Types()
            .That()
            .ResideInNamespace("TaskManager.Domain")
            .Should()
            .NotDependOnAnyTypesThat()
            .ResideInNamespaceMatching(@"^Microsoft\.EntityFrameworkCore")
            .Because("модель задач не має знати, чим її зберігають")
            .Check(Solution);
    }

    [Fact]
    public void EndpointGroupsAreNamedByConvention()
    {
        Classes()
            .That()
            .ResideInNamespace("TaskManager.Api.Endpoints")
            .And()
            .AreAbstract()
            .And()
            .AreSealed()
            .Should()
            .HaveNameEndingWith("Endpoints")
            .Check(Solution);
    }
}
