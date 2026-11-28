using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace RateLimitingDemo.Tests;

public class RateLimitingTests
{
    private static WebApplicationFactory<Program> CreateFactory()
    {
        var tempDb = Path.Combine(Path.GetTempPath(), $"rl-test-{Guid.NewGuid():N}.db");

        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((_, config) =>
                {
                    config.AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["DatabasePath"] = tempDb
                    });
                });
            });
    }

    [Fact]
    public async Task FixedWindow_Returns429_WithRetryAfter_AfterPermitLimit()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        for (var i = 0; i < 5; i++)
        {
            var ok = await client.GetAsync("/api/fixed");
            Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        }

        var rejected = await client.GetAsync("/api/fixed");
        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
        Assert.True(rejected.Headers.Contains("Retry-After"));
    }

    [Fact]
    public async Task HealthEndpoint_IsNeverRateLimited()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        for (var i = 0; i < 15; i++)
        {
            var response = await client.GetAsync("/health");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }

    [Fact]
    public async Task AdaptivePolicy_GivesIndependentAndHigherLimit_ToProApiKey()
    {
        await using var factory = CreateFactory();
        using var anonClient = factory.CreateClient();
        using var proClient = factory.CreateClient();
        proClient.DefaultRequestHeaders.Add("X-Api-Key", "sk_test_pro_demo_key_002");

        // Анонімний клієнт вичерпує свій ліміт (3 запити)
        for (var i = 0; i < 3; i++)
            Assert.Equal(HttpStatusCode.OK, (await anonClient.GetAsync("/api/adaptive")).StatusCode);

        Assert.Equal(HttpStatusCode.TooManyRequests,
            (await anonClient.GetAsync("/api/adaptive")).StatusCode);

        // Pro API-ключ має власну партицію і ліміт 15
        for (var i = 0; i < 10; i++)
            Assert.Equal(HttpStatusCode.OK, (await proClient.GetAsync("/api/adaptive")).StatusCode);
    }

    [Fact]
    public async Task AuthLogin_BlocksAfter5FailedAttempts()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var badPayload = new { email = "free@demo.local", password = "WrongPassword!" };

        for (var i = 0; i < 5; i++)
        {
            var response = await client.PostAsJsonAsync("/auth/login", badPayload);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        var blocked = await client.PostAsJsonAsync("/auth/login", badPayload);
        Assert.Equal(HttpStatusCode.TooManyRequests, blocked.StatusCode);
        Assert.True(blocked.Headers.Contains("Retry-After"));
    }
}
