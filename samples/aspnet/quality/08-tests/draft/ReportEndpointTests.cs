using System.Net.Http.Json;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Domain;
using TaskManager.Infrastructure;
using Xunit;

namespace TaskManager.Api.Tests;

public sealed class ReportEndpointTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Fact]
    public async Task ReportCountsOpenAndUrgentTasks()
    {
        // власний проєкт: дані інших тестів не змінюють підрахунок
        var projectId = await SeedProjectAsync(
            new TaskItem
            {
                Title = "Done",
                Description = "",
                IsDone = true,
            },
            new TaskItem
            {
                Title = "Ship release",
                Description = "",
                Priority = Priority.High,
            }
        );

        var report = await _client.GetFromJsonAsync<Report>(
            $"/projects/{projectId}/report",
            Cancel
        );

        report
            .Should()
            .BeEquivalentTo(
                new
                {
                    Total = 2,
                    Open = 1,
                    HasHigh = true,
                }
            );
    }

    [Fact]
    public async Task DigestListsUrgentTasksFromPreviousDays()
    {
        await SeedProjectAsync(
            new TaskItem
            {
                Title = "Prepare the release",
                Description = "",
                Priority = Priority.High,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
            }
        );

        var digest = await _client.GetStringAsync("/digest", Cancel);

        digest.Should().StartWith("RELEASE").And.Contain("! Prepare the release");
    }

    private async Task<int> SeedProjectAsync(params TaskItem[] tasks)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // ProjectId задачам з колекції EF Core проставить сам
        var project = new Project { Name = "Test", Tasks = [.. tasks] };
        db.Projects.Add(project);
        await db.SaveChangesAsync(Cancel);

        return project.Id;
    }

    private sealed record Report(int Total, int Open, bool HasHigh);
}
