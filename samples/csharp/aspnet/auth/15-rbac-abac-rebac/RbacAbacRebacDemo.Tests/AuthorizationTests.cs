using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace RbacAbacRebacDemo.Tests;

public class AuthorizationTests
{
    private static WebApplicationFactory<Program> CreateFactory()
    {
        var tempDb = Path.Combine(Path.GetTempPath(), $"authz-test-{Guid.NewGuid():N}.db");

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

    private static HttpClient CreateClientAs(WebApplicationFactory<Program> factory, string email)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Demo-User", email);
        return client;
    }

    [Fact]
    public async Task Rbac_EditorCannotDelete_AdminCanDelete()
    {
        await using var factory = CreateFactory();
        using var bob = CreateClientAs(factory, "bob@corp.local");
        using var alice = CreateClientAs(factory, "alice@corp.local");

        var bobRes = await bob.DeleteAsync("/api/rbac/documents/1");
        Assert.Equal(HttpStatusCode.Forbidden, bobRes.StatusCode);

        var aliceRes = await alice.DeleteAsync("/api/rbac/documents/1");
        Assert.Equal(HttpStatusCode.OK, aliceRes.StatusCode);
    }

    [Fact]
    public async Task Abac_OwnerCanEditDraft_CannotEditPublished()
    {
        await using var factory = CreateFactory();
        using var bob = CreateClientAs(factory, "bob@corp.local");

        var payload = new { title = "Updated", content = "Text" };

        // Документ #1: owner = bob, status = draft -> 200
        var draftRes = await bob.PutAsJsonAsync("/api/abac/documents/1", payload);
        Assert.Equal(HttpStatusCode.OK, draftRes.StatusCode);

        // Документ #2: owner = bob, status = published -> 403
        var pubRes = await bob.PutAsJsonAsync("/api/abac/documents/2", payload);
        Assert.Equal(HttpStatusCode.Forbidden, pubRes.StatusCode);
    }

    [Fact]
    public async Task Abac_ConfidentialDocument_BlockedForOtherDepartment()
    {
        await using var factory = CreateFactory();
        using var dave = CreateClientAs(factory, "dave@corp.local");   // engineering
        using var carol = CreateClientAs(factory, "carol@corp.local"); // finance, owner

        Assert.Equal(HttpStatusCode.Forbidden, (await dave.GetAsync("/api/abac/documents/3")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await carol.GetAsync("/api/abac/documents/3")).StatusCode);
    }

    [Fact]
    public async Task Rebac_GroupMemberCanView_NonMemberGetsAccessAfterShare()
    {
        await using var factory = CreateFactory();
        using var dave = CreateClientAs(factory, "dave@corp.local");
        using var carol = CreateClientAs(factory, "carol@corp.local");
        using var bob = CreateClientAs(factory, "bob@corp.local");

        // Дейв має доступ через team:engineering#member
        Assert.Equal(HttpStatusCode.OK, (await dave.GetAsync("/api/rebac/documents/1")).StatusCode);

        // Керол спочатку не має доступу
        Assert.Equal(HttpStatusCode.Forbidden, (await carol.GetAsync("/api/rebac/documents/1")).StatusCode);

        // Боб (owner) ділиться документом #1 з Керол
        var shareRes = await bob.PostAsJsonAsync("/api/rebac/documents/1/share", new
        {
            subjectType = "user",
            subjectId = "carol",
            relation = "viewer"
        });
        Assert.Equal(HttpStatusCode.Created, shareRes.StatusCode);

        // Тепер Керол має доступ
        Assert.Equal(HttpStatusCode.OK, (await carol.GetAsync("/api/rebac/documents/1")).StatusCode);
    }
}
