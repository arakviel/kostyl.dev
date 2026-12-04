using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace OidcKeycloak.Tests;

public sealed class ProtectedApiAuthTests : IClassFixture<ProtectedApiAuthTests.ApiFactory>
{
    private readonly ApiFactory _factory;

    public ProtectedApiAuthTests(ApiFactory factory) => _factory = factory;

    [Fact]
    public async Task PublicEndpoint_AllowsAnonymous()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/public");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task OrdersEndpoint_WithoutToken_Returns401()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/orders");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AdminEndpoint_WithStudentRole_Returns403()
    {
        var client = _factory.CreateClient();
        var token = _factory.IssueToken("olena", realmRoles: ["student"], clientRoles: ["orders.read"]);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var ordersResp = await client.GetAsync("/api/orders");
        Assert.Equal(HttpStatusCode.OK, ordersResp.StatusCode);

        var adminResp = await client.GetAsync("/api/admin/stats");
        Assert.Equal(HttpStatusCode.Forbidden, adminResp.StatusCode);
    }

    [Fact]
    public async Task AdminEndpoint_WithAdminRole_Returns200()
    {
        var client = _factory.CreateClient();
        var token = _factory.IssueToken("taras", realmRoles: ["student", "admin"], clientRoles: ["orders.write"]);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var adminResp = await client.GetAsync("/api/admin/stats");
        Assert.Equal(HttpStatusCode.OK, adminResp.StatusCode);

        var createResp = await client.PostAsJsonAsync("/api/orders", new { Item = "USB-C Hub", Amount = 1400m });
        Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);
    }

    public sealed class ApiFactory : WebApplicationFactory<Program>
    {
        private readonly RSA _rsa = RSA.Create(2048);
        private RsaSecurityKey SigningKey => new(_rsa) { KeyId = "test-key-1" };

        protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
                {
                    options.Authority = null;
                    options.ConfigurationManager = null;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = "http://localhost:8080/realms/kostyl-demo",
                        ValidateAudience = true,
                        ValidAudience = "orders-api",
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = SigningKey,
                        NameClaimType = "preferred_username",
                        RoleClaimType = ClaimTypes.Role
                    };
                });
            });
        }

        public string IssueToken(string username, string[] realmRoles, string[] clientRoles)
        {
            var creds = new SigningCredentials(SigningKey, SecurityAlgorithms.RsaSha256);
            var realmJson = System.Text.Json.JsonSerializer.Serialize(new { roles = realmRoles });
            var resourceJson = System.Text.Json.JsonSerializer.Serialize(new Dictionary<string, object>
            {
                ["orders-api"] = new { roles = clientRoles }
            });

            var claims = new List<Claim>
            {
                new("sub", Guid.NewGuid().ToString()),
                new("preferred_username", username),
                new("azp", "webapp-a"),
                new("realm_access", realmJson, JsonClaimValueTypes.Json),
                new("resource_access", resourceJson, JsonClaimValueTypes.Json)
            };

            var token = new JwtSecurityToken(
                issuer: "http://localhost:8080/realms/kostyl-demo",
                audience: "orders-api",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(5),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing) _rsa.Dispose();
        }
    }
}
