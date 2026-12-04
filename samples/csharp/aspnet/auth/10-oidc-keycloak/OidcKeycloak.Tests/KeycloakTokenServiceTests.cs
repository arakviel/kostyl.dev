using System.Net;
using System.Text;
using M2mWorker;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace OidcKeycloak.Tests;

public sealed class KeycloakTokenServiceTests
{
    [Fact]
    public async Task GetAccessTokenAsync_CachesTokenAcrossConcurrentRequests()
    {
        var callCount = 0;
        var handler = new StubHandler(async () =>
        {
            Interlocked.Increment(ref callCount);
            await Task.Delay(30);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"access_token":"jwt-m2m-token-1","expires_in":300}""",
                    Encoding.UTF8,
                    "application/json")
            };
        });

        using var http = new HttpClient(handler);
        var options = new KeycloakClientOptions("http://localhost:8080/token", "m2m-worker", "secret");
        using var service = new KeycloakTokenService(http, options, NullLogger<KeycloakTokenService>.Instance);

        var tasks = Enumerable.Range(0, 10).Select(_ => service.GetAccessTokenAsync());
        var tokens = await Task.WhenAll(tasks);

        Assert.Equal(1, callCount);
        Assert.All(tokens, t => Assert.Equal("jwt-m2m-token-1", t));
    }

    private sealed class StubHandler(Func<Task<HttpResponseMessage>> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            responder();
    }
}
