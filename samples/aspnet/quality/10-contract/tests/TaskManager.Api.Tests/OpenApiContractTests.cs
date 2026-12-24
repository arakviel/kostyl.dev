using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using NJsonSchema;
using Xunit;

namespace TaskManager.Api.Tests;

public sealed class OpenApiContractTests(ApiFactory factory)
{
    /// <summary>Копія openapi.json з кореня, яку build кладе поруч із тестами.</summary>
    private static readonly JsonNode Contract = JsonNode.Parse(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "openapi.json"))
    )!;

    private readonly HttpClient _client = factory.CreateClient();

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("get", "/tasks", "/tasks")]
    [InlineData("get", "/tasks/search?q=a", "/tasks/search")]
    [InlineData("get", "/tasks/1/assignee", "/tasks/{id}/assignee")]
    [InlineData("get", "/tasks/999/assignee", "/tasks/{id}/assignee")]
    [InlineData("post", "/tasks/2/complete", "/tasks/{id}/complete")]
    [InlineData("post", "/tasks/999/complete", "/tasks/{id}/complete")]
    [InlineData("get", "/projects/1/report", "/projects/{id}/report")]
    [InlineData("get", "/digest", "/digest")]
    public async Task ResponseMatchesContract(string method, string url, string path)
    {
        using var request = new HttpRequestMessage(HttpMethod.Parse(method), url);
        var response = await _client.SendAsync(request, Cancel);

        await AssertMatchesContractAsync(response, path, method);
    }

    [Theory]
    [InlineData("""{"title":"Write docs","description":"","priority":1,"projectId":1}""")]
    [InlineData("""{"title":"Write docs","description":"","priority":1,"projectId":999}""")]
    [InlineData("""{"description":"","priority":1,"projectId":1}""")]
    public async Task PostTaskMatchesContract(string body)
    {
        using var request = new StringContent(body, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("/tasks", request, Cancel);

        await AssertMatchesContractAsync(response, "/tasks", "post");
    }

    private static async Task AssertMatchesContractAsync(
        HttpResponseMessage response,
        string path,
        string method
    )
    {
        var status = ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture);
        var declared = Contract["paths"]![path]![method]!["responses"]![status];
        declared.Should().NotBeNull("статус {0} має бути описаний у openapi.json", status);

        var body = await response.Content.ReadAsStringAsync(Cancel);
        if (declared["content"] is not JsonObject content)
        {
            body.Should().BeEmpty("openapi.json не описує тіла для статусу {0}", status);
            return;
        }

        var mediaType = response.Content.Headers.ContentType?.MediaType ?? "";
        content.Select(c => c.Key).Should().Contain(mediaType);

        if (!mediaType.EndsWith("json", StringComparison.Ordinal))
        {
            return;
        }

        // NJsonSchema шукає посилання в definitions, а не в components
        var root = new JsonObject
        {
            ["allOf"] = new JsonArray(content[mediaType]!["schema"]!.DeepClone()),
            ["definitions"] = Contract["components"]!["schemas"]!.DeepClone(),
        };
        var json = root.ToJsonString()
            .Replace("#/components/schemas/", "#/definitions/", StringComparison.Ordinal);
        var schema = await JsonSchema.FromJsonAsync(json, Cancel);

        schema.Validate(body).Should().BeEmpty("тіло має відповідати схемі: {0}", body);
    }
}
