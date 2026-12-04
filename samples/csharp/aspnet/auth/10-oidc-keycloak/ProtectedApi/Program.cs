using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ProtectedApi;

var builder = WebApplication.CreateBuilder(args);

var keycloakSection = builder.Configuration.GetSection("Keycloak");
var authority = keycloakSection["Authority"] ?? "http://localhost:8080/realms/kostyl-demo";
var audience = keycloakSection["Audience"] ?? "orders-api";
var requireHttps = keycloakSection.GetValue("RequireHttpsMetadata", true);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = authority;
        options.Audience = audience;
        options.RequireHttpsMetadata = requireHttps;

        // Зберігаємо оригінальні назви OIDC-клеймів (sub, preferred_username, email) без legacy-мапінгу WS-Federation
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = authority,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = "preferred_username",
            RoleClaimType = ClaimTypes.Role
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("OrdersRead", policy =>
        policy.RequireAuthenticatedUser())
    .AddPolicy("OrdersWrite", policy =>
        policy.RequireAssertion(ctx =>
            ctx.User.IsInRole("admin") ||
            ctx.User.HasClaim("client_role", "orders.write")))
    .AddPolicy("AdminOnly", policy =>
        policy.RequireRole("admin"));

builder.Services.AddSingleton<IClaimsTransformation, KeycloakRolesClaimsTransformer>();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

var orders = new List<OrderDto>
{
    new(101, "Механічна клавіатура", 3200m, "olena"),
    new(102, "Монітор 27\" IPS", 11500m, "taras")
};

app.MapGet("/api/public", () => Results.Ok(new
{
    Service = "ProtectedApi (orders-api)",
    Status = "online",
    AuthRequired = false
}));

app.MapGet("/api/me", (ClaimsPrincipal user) => Results.Ok(new
{
    Subject = user.FindFirstValue("sub"),
    Username = user.Identity?.Name ?? user.FindFirstValue("preferred_username"),
    ClientId = user.FindFirstValue("azp"),
    RealmRoles = user.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray(),
    ClientRoles = user.FindAll("client_role").Select(c => c.Value).ToArray()
})).RequireAuthorization();

app.MapGet("/api/orders", () => Results.Ok(orders))
    .RequireAuthorization("OrdersRead");

app.MapPost("/api/orders", (CreateOrderRequest req, ClaimsPrincipal user) =>
{
    var owner = user.Identity?.Name ?? user.FindFirstValue("azp") ?? "unknown";
    var created = new OrderDto(orders.Count + 101, req.Item, req.Amount, owner);
    orders.Add(created);
    return Results.Created($"/api/orders/{created.Id}", created);
}).RequireAuthorization("OrdersWrite");

app.MapGet("/api/admin/stats", () => Results.Ok(new
{
    TotalOrders = orders.Count,
    TotalRevenue = orders.Sum(o => o.Amount)
})).RequireAuthorization("AdminOnly");

app.Run();

public sealed record OrderDto(int Id, string Item, decimal Amount, string CreatedBy);
public sealed record CreateOrderRequest(string Item, decimal Amount);

public partial class Program;
