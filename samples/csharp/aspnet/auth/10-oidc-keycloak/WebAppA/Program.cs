using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

var builder = WebApplication.CreateBuilder(args);

var oidc = builder.Configuration.GetSection("OpenIdConnect");
var apiBaseUrl = builder.Configuration["ProtectedApi:BaseUrl"] ?? "http://localhost:5003";

builder.Services.AddHttpClient("ProtectedApi", c => c.BaseAddress = new Uri(apiBaseUrl));

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
    })
    .AddCookie(options =>
    {
        // Унікальна назва cookie, щоб на localhost не перетинатися з WebAppB
        options.Cookie.Name = ".KostylDemo.WebAppA";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(1);
    })
    .AddOpenIdConnect(options =>
    {
        options.Authority = oidc["Authority"];
        options.ClientId = oidc["ClientId"];
        options.ClientSecret = oidc["ClientSecret"];
        options.RequireHttpsMetadata = oidc.GetValue("RequireHttpsMetadata", true);

        // Authorization Code Flow + PKCE (увімкнено за замовчуванням у ASP.NET Core)
        options.ResponseType = OpenIdConnectResponseType.Code;
        options.UsePkce = true;

        // Зберігаємо id_token, access_token та refresh_token у cookie-сесії
        options.SaveTokens = true;
        options.GetClaimsFromUserInfoEndpoint = true;
        options.MapInboundClaims = false;

        options.Scope.Clear();
        options.Scope.Add("openid");
        options.Scope.Add("profile");
        options.Scope.Add("email");
        options.Scope.Add("orders-api-audience");

        options.TokenValidationParameters.NameClaimType = "preferred_username";
        options.TokenValidationParameters.RoleClaimType = "roles";
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", (ClaimsPrincipal user) =>
{
    var isAuth = user.Identity?.IsAuthenticated == true;
    var name = WebUtility.HtmlEncode(user.Identity?.Name ?? "Гість");
    var html = $$"""
        <!doctype html>
        <html lang="uk">
        <head>
          <meta charset="utf-8" />
          <title>WebApp A — OIDC Demo</title>
          <style>{{PageStyles}}</style>
        </head>
        <body>
          <div class="card">
            <span class="badge">WebApp A (localhost:5001)</span>
            <h1>Демо OpenID Connect + Keycloak</h1>
            <p>Статус: <strong>{{(isAuth ? $"Автентифікований як {name}" : "Не автентифікований")}}</strong></p>
            <div class="actions">
              <a class="btn primary" href="/profile">{{(isAuth ? "Відкрити профіль і токени" : "Увійти через Keycloak")}}</a>
              <a class="btn" href="http://localhost:5002/profile">Перейти в WebApp B (SSO)</a>
              {{(isAuth ? """<a class="btn danger" href="/logout">Вийти (Single Sign-Out)</a>""" : "")}}
            </div>
          </div>
        </body>
        </html>
        """;
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapGet("/profile", async (HttpContext ctx, IHttpClientFactory httpFactory) =>
{
    var idToken = await ctx.GetTokenAsync("id_token");
    var accessToken = await ctx.GetTokenAsync("access_token");

    string apiResult;
    try
    {
        var client = httpFactory.CreateClient("ProtectedApi");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        var resp = await client.GetAsync("/api/orders");
        var body = await resp.Content.ReadAsStringAsync();
        apiResult = $"HTTP {(int)resp.StatusCode} {resp.StatusCode}\n{FormatJson(body)}";
    }
    catch (Exception ex)
    {
        apiResult = $"ProtectedApi недоступний: {ex.Message}";
    }

    var claimsRows = new StringBuilder();
    foreach (var c in ctx.User.Claims.Take(16))
    {
        claimsRows.Append($"<tr><td><code>{WebUtility.HtmlEncode(c.Type)}</code></td><td>{WebUtility.HtmlEncode(c.Value)}</td></tr>");
    }

    var html = $$"""
        <!doctype html>
        <html lang="uk">
        <head>
          <meta charset="utf-8" />
          <title>Профіль — WebApp A</title>
          <style>{{PageStyles}}</style>
        </head>
        <body>
          <div class="card">
            <div class="header-row">
              <div>
                <span class="badge">WebApp A (localhost:5001)</span>
                <h1>Профіль: {{WebUtility.HtmlEncode(ctx.User.Identity?.Name ?? "unknown")}}</h1>
              </div>
              <div class="actions">
                <a class="btn" href="http://localhost:5002/profile">Відкрити WebApp B (SSO)</a>
                <a class="btn danger" href="/logout">Вийти (SSO Logout)</a>
              </div>
            </div>

            <h2>Отримані Claims (ClaimsPrincipal)</h2>
            <table>
              <thead><tr><th>Claim Type</th><th>Value</th></tr></thead>
              <tbody>{{claimsRows}}</tbody>
            </table>

            <div class="grid">
              <div>
                <h2>Декодований ID Token (Payload)</h2>
                <pre>{{WebUtility.HtmlEncode(DecodeJwtPayload(idToken))}}</pre>
              </div>
              <div>
                <h2>Виклик ProtectedApi (GET /api/orders)</h2>
                <pre>{{WebUtility.HtmlEncode(apiResult)}}</pre>
              </div>
            </div>
          </div>
        </body>
        </html>
        """;

    return Results.Content(html, "text/html; charset=utf-8");
}).RequireAuthorization();

app.MapGet("/logout", () =>
    Results.SignOut(
        new AuthenticationProperties { RedirectUri = "/" },
        [
            CookieAuthenticationDefaults.AuthenticationScheme,
            OpenIdConnectDefaults.AuthenticationScheme
        ]));

app.Run();

static string DecodeJwtPayload(string? jwt)
{
    if (string.IsNullOrWhiteSpace(jwt)) return "(відсутній)";
    var parts = jwt.Split('.');
    if (parts.Length < 2) return "(невалідний JWT)";
    var payload = parts[1].Replace('-', '+').Replace('_', '/');
    payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
    var json = Encoding.UTF8.GetString(Convert.FromBase64String(payload));
    return FormatJson(json);
}

static string FormatJson(string raw)
{
    try
    {
        using var doc = JsonDocument.Parse(raw);
        return JsonSerializer.Serialize(doc, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
    }
    catch
    {
        return raw;
    }
}

partial class Program
{
    private const string PageStyles = """
        body { font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif; background: #f8fafc; color: #0f172a; margin: 0; padding: 32px; }
        .card { max-width: 1120px; margin: 0 auto; background: #ffffff; border: 1px solid #e2e8f0; border-radius: 12px; padding: 28px; box-shadow: 0 1px 3px rgba(0,0,0,.05); }
        .badge { display: inline-block; background: #dbeafe; color: #1d4ed8; font-weight: 600; font-size: 13px; padding: 4px 10px; border-radius: 999px; margin-bottom: 8px; }
        .header-row { display: flex; justify-content: space-between; align-items: flex-start; gap: 16px; flex-wrap: wrap; }
        h1 { margin: 4px 0 12px; font-size: 24px; }
        h2 { margin: 22px 0 10px; font-size: 16px; color: #334155; }
        .actions { display: flex; gap: 10px; flex-wrap: wrap; margin-top: 12px; }
        .btn { display: inline-block; padding: 9px 16px; border-radius: 8px; text-decoration: none; font-weight: 600; font-size: 14px; border: 1px solid #cbd5e1; color: #0f172a; background: #fff; }
        .btn.primary { background: #2563eb; border-color: #2563eb; color: #fff; }
        .btn.danger { background: #dc2626; border-color: #dc2626; color: #fff; }
        table { width: 100%; border-collapse: collapse; font-size: 13px; }
        th, td { text-align: left; padding: 7px 10px; border-bottom: 1px solid #e2e8f0; }
        th { background: #f1f5f9; color: #334155; }
        .grid { display: grid; grid-template-columns: 1fr 1fr; gap: 18px; margin-top: 12px; }
        pre { background: #0f172a; color: #e2e8f0; padding: 14px; border-radius: 8px; font-size: 12px; overflow-x: auto; max-height: 360px; margin: 0; }
        """;
}
