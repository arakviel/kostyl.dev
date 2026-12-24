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
    public async Task CreatedTaskHasTrimmedTitle()
    {
        var response = await PostTaskAsync("  Write tests  ");

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var task = await response.Content.ReadFromJsonAsync<TaskItem>(Cancel);
        task!.Title.Should().Be("Write tests");
        task.Priority.Should().Be(Priority.High);
    }

    [Fact]
    public async Task BlankTitleIsRejected()
    {
        var response = await PostTaskAsync("   ");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task TooLongTitleIsRejected()
    {
        var response = await PostTaskAsync(new string('a', 101));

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
    public async Task CompletedTaskGetsDate()
    {
        var response = await _client.PostAsync("/tasks/2/complete", content: null, Cancel);

        var task = await response.Content.ReadFromJsonAsync<TaskItem>(Cancel);
        task!.IsDone.Should().BeTrue();
        task.CompletedAt.Should().NotBeNull();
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
}
