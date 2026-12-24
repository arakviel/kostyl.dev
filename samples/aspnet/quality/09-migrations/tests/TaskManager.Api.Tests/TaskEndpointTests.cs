using System.Net;
using System.Net.Http.Json;
using AwesomeAssertions;
using TaskManager.Domain;
using Xunit;

namespace TaskManager.Api.Tests;

public sealed class TaskEndpointTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Fact]
    public async Task ListContainsSeededTasks()
    {
        var tasks = await _client.GetFromJsonAsync<List<TaskItem>>("/tasks", Cancel);

        tasks.Should().Contain(task => task.Title == "Set up the repository");
        tasks.Select(task => task.Id).Should().BeInAscendingOrder();
    }

    [Fact]
    public async Task SearchTreatsSqlAsText()
    {
        var found = await _client.GetFromJsonAsync<List<string>>(
            "/tasks/search?q=%27%20OR%201%3D1%20--",
            Cancel
        );

        found.Should().BeEmpty();
    }

    [Fact]
    public async Task CreatedTaskIsSavedWithTrimmedTitle()
    {
        var response = await PostTaskAsync("  Write tests  ");

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<TaskItem>(Cancel);
        response.Headers.Location!.OriginalString.Should().Be($"/tasks/{created!.Id}");

        var saved = await FindTaskAsync(created.Id);
        saved.Title.Should().Be("Write tests");
        saved.Priority.Should().Be(Priority.High);
    }

    [Fact]
    public async Task DueDateIsSaved()
    {
        var response = await _client.PostAsJsonAsync(
            "/tasks",
            new
            {
                title = "Pay the invoice",
                description = "",
                priority = 1,
                projectId = 1,
                dueDate = "2026-04-01",
            },
            Cancel
        );

        var created = await response.Content.ReadFromJsonAsync<TaskItem>(Cancel);
        var saved = await FindTaskAsync(created!.Id);
        saved.DueDate.Should().Be(new DateOnly(2026, 4, 1));
    }

    [Theory]
    [InlineData(1, HttpStatusCode.Created)]
    [InlineData(100, HttpStatusCode.Created)]
    [InlineData(101, HttpStatusCode.BadRequest)]
    public async Task TitleLengthIsChecked(int length, HttpStatusCode expected)
    {
        var response = await PostTaskAsync(new string('a', length));

        response.StatusCode.Should().Be(expected);
    }

    [Fact]
    public async Task BlankTitleIsRejected()
    {
        var response = await PostTaskAsync("   ");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UnknownProjectIsRejected()
    {
        var response = await _client.PostAsJsonAsync(
            "/tasks",
            new
            {
                title = "Orphan",
                description = "",
                priority = 1,
                projectId = 404,
            },
            Cancel
        );

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CompletedTaskIsSavedWithDate()
    {
        var response = await _client.PostAsync("/tasks/2/complete", content: null, Cancel);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var saved = await FindTaskAsync(2);
        saved.IsDone.Should().BeTrue();
        saved.CompletedAt.Should().NotBeNull();
    }

    [Theory]
    [InlineData("/tasks/404/complete", "POST")]
    [InlineData("/tasks/404/assignee", "GET")]
    public async Task UnknownTaskIsNotFound(string url, string method)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), url);

        var response = await _client.SendAsync(request, Cancel);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task AssigneeIsReturnedWithEmail()
    {
        var body = await _client.GetStringAsync("/tasks/1/assignee", Cancel);

        body.Should().Contain("iryna@example.com");
    }

    private Task<HttpResponseMessage> PostTaskAsync(string title) =>
        _client.PostAsJsonAsync(
            "/tasks",
            new
            {
                title,
                description = "",
                priority = Priority.High,
                projectId = 1,
            },
            Cancel
        );

    private async Task<TaskItem> FindTaskAsync(int id)
    {
        // читання окремим запитом доводить, що зміна дійшла до бази
        var tasks = await _client.GetFromJsonAsync<List<TaskItem>>("/tasks", Cancel);
        return tasks!.Single(task => task.Id == id);
    }
}
