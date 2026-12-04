using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

var builder = WebApplication.CreateBuilder(args);

var oidc = builder.Configuration.GetSection("OpenIdConnect");

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
    })
    .AddCookie(options =>
    {
        // Власна назва cookie, незалежна від WebAppA
        options.Cookie.Name = ".KostylDemo.WebAppB";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
    })
    .AddOpenIdConnect(options =>
    {
        options.Authority = oidc["Authority"];
        options.ClientId = oidc["ClientId"];
        options.ClientSecret = oidc["ClientSecret"];
        options.RequireHttpsMetadata = oidc.GetValue("RequireHttpsMetadata", true);
        options.ResponseType = OpenIdConnectResponseType.Code;
        options.UsePkce = true;
        options.SaveTokens = true;
        options.MapInboundClaims = false;

        options.Scope.Clear();
        options.Scope.Add("openid");
        options.Scope.Add("profile");
        options.Scope.Add("email");

        options.TokenValidationParameters.NameClaimType = "preferred_username";
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", (ClaimsPrincipal user) =>
{
    var isAuth = user.Identity?.IsAuthenticated == true;
    return Results.Content($$"""
        <!doctype html>
        <html lang="uk">
        <head><meta charset="utf-8" /><title>WebApp B — SSO Demo</title>
        <style>
          body { font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif; background: #f0fdf4; color: #0f172a; padding: 32px; }
          .card { max-width: 720px; margin: 0 auto; background: #fff; border: 1px solid #bbf7d0; border-radius: 12px; padding: 28px; }
          .badge { display: inline-block; background: #dcfce7; color: #166534; font-weight: 600; font-size: 13px; padding: 4px 10px; border-radius: 999px; }
          .btn { display: inline-block; padding: 9px 16px; border-radius: 8px; text-decoration: none; font-weight: 600; font-size: 14px; background: #16a34a; color: #fff; margin-right: 8px; }
        </style>
        </head>
        <body>
          <div class="card">
            <span class="badge">WebApp B (localhost:5002) — SSO Demo</span>
            <h1>Другий застосунок у тому самому Realm</h1>
            <p>Статус: <strong>{{(isAuth ? $"Увійшов як {WebUtility.HtmlEncode(user.Identity?.Name)}" : "Не автентифікований")}}</strong></p>
            <a class="btn" href="/profile">Відкрити профіль (перевірити SSO)</a>
            <a class="btn" style="background:#475569" href="http://localhost:5001/profile">Назад у WebApp A</a>
          </div>
        </body>
        </html>
        """, "text/html; charset=utf-8");
});

app.MapGet("/profile", (ClaimsPrincipal user) =>
{
    var username = WebUtility.HtmlEncode(user.Identity?.Name ?? "unknown");
    var email = WebUtility.HtmlEncode(user.FindFirstValue("email") ?? "-");
    var sub = WebUtility.HtmlEncode(user.FindFirstValue("sub") ?? "-");

    return Results.Content($$"""
        <!doctype html>
        <html lang="uk">
        <head><meta charset="utf-8" /><title>SSO Профіль — WebApp B</title>
        <style>
          body { font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif; background: #f0fdf4; color: #0f172a; padding: 32px; }
          .card { max-width: 720px; margin: 0 auto; background: #fff; border: 1px solid #bbf7d0; border-radius: 12px; padding: 28px; }
          .badge { display: inline-block; background: #dcfce7; color: #166534; font-weight: 600; font-size: 13px; padding: 4px 10px; border-radius: 999px; }
          .ok { background: #ecfdf5; border: 1px solid #86efac; padding: 12px 14px; border-radius: 8px; margin: 14px 0; }
          .btn { display: inline-block; padding: 9px 16px; border-radius: 8px; text-decoration: none; font-weight: 600; font-size: 14px; background: #2563eb; color: #fff; margin-right: 8px; }
          .btn.danger { background: #dc2626; }
        </style>
        </head>
        <body>
          <div class="card">
            <span class="badge">WebApp B (localhost:5002) — SSO Demo</span>
            <h1>Вхід виконано без повторного введення пароля</h1>
            <div class="ok">
              Keycloak розпізнав активну cookie-сесію <code>KEYCLOAK_SESSION</code> і автоматично видав <code>authorization_code</code> для клієнта <code>webapp-b</code>.
            </div>
            <p><strong>Користувач:</strong> {{username}}</p>
            <p><strong>Email:</strong> {{email}}</p>
            <p><strong>Subject (sub):</strong> <code>{{sub}}</code></p>
            <a class="btn" href="http://localhost:5001/profile">Повернутися в WebApp A</a>
            <a class="btn danger" href="/logout">Вийти (SSO Logout)</a>
          </div>
        </body>
        </html>
        """, "text/html; charset=utf-8");
}).RequireAuthorization();

app.MapGet("/logout", () =>
    Results.SignOut(
        new AuthenticationProperties { RedirectUri = "/" },
        [
            CookieAuthenticationDefaults.AuthenticationScheme,
            OpenIdConnectDefaults.AuthenticationScheme
        ]));

app.Run();
