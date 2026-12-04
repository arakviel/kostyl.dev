using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using ProtectedApi;
using Xunit;

namespace OidcKeycloak.Tests;

public sealed class KeycloakRolesClaimsTransformerTests
{
    private static KeycloakRolesClaimsTransformer CreateTransformer(string clientId = "orders-api")
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Keycloak:ClientId"] = clientId
            })
            .Build();
        return new KeycloakRolesClaimsTransformer(config);
    }

    [Fact]
    public async Task TransformAsync_ExtractsRealmAndClientRoles()
    {
        var identity = new ClaimsIdentity(
        [
            new Claim("sub", "user-1"),
            new Claim("realm_access", """{"roles":["student","admin"]}"""),
            new Claim("resource_access", """{"orders-api":{"roles":["orders.read","orders.write"]}}""")
        ], authenticationType: "Bearer");

        var principal = new ClaimsPrincipal(identity);
        var transformer = CreateTransformer();

        var transformed = await transformer.TransformAsync(principal);

        Assert.True(transformed.IsInRole("student"));
        Assert.True(transformed.IsInRole("admin"));
        Assert.True(transformed.HasClaim("client_role", "orders.read"));
        Assert.True(transformed.HasClaim("client_role", "orders.write"));
    }

    [Fact]
    public async Task TransformAsync_IsIdempotent_WhenCalledMultipleTimes()
    {
        var identity = new ClaimsIdentity(
        [
            new Claim("realm_access", """{"roles":["admin"]}""")
        ], authenticationType: "Bearer");

        var principal = new ClaimsPrincipal(identity);
        var transformer = CreateTransformer();

        await transformer.TransformAsync(principal);
        await transformer.TransformAsync(principal);

        var adminClaims = principal.FindAll(ClaimTypes.Role).Where(c => c.Value == "admin").ToList();
        Assert.Single(adminClaims);
    }
}
