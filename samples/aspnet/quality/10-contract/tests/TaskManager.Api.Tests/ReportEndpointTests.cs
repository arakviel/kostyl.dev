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
        var now = DateTime.UtcNow;
        var projectId = await SeedProjectAsync(
            new TaskItem
            {
                Title = "Done",
                Description = "",
                IsDone = true,
                CreatedAt = now,
            },
            Urgent("Ship release", now),
            new TaskItem
            {
                Title = "Fix typo",
                Description = "",
                CreatedAt = now,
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
                    Total = 3,
                    Open = 2,
                    HasHigh = true,
                }
            );
        report.GeneratedAt.Should().MatchRegex(@"^\d{2}\.\d{2}\.\d{4} \d{2}:\d{2}$");
    }

    [Fact]
    public async Task DigestListsUrgentTasksFromPreviousDays()
    {
        var yesterday = DateTime.UtcNow.AddDays(-1);

        await SeedProjectAsync(
            Urgent("Prepare the release", yesterday),
            Urgent("Already done", yesterday, done: true),
            Urgent("Added today", DateTime.UtcNow),
            new TaskItem
            {
                Title = "Not urgent",
                Description = "",
                CreatedAt = yesterday,
            }
        );

        var digest = await _client.GetStringAsync("/digest", Cancel);

        digest.Should().StartWith("RELEASE").And.Contain("! Prepare the release");
        digest.Should().NotContain("Already done").And.NotContain("Added today");
        digest.Should().NotContain("Not urgent");
    }

    private static TaskItem Urgent(string title, DateTime createdAt, bool done = false) =>
        new()
        {
            Title = title,
            Description = "",
            Priority = Priority.High,
            CreatedAt = createdAt,
            IsDone = done,
        };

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

    private sealed record Report(int Total, int Open, bool HasHigh, string GeneratedAt);
}
