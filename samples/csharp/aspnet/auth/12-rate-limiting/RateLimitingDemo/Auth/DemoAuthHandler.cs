using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace RateLimitingDemo.Auth;

public class DemoAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    AppDbContext db)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "DemoApiKey";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // 1. Перевірка X-Api-Key (у форматі лекції 11: шукаємо SHA-256 хеш у SQLite)
        if (Request.Headers.TryGetValue("X-Api-Key", out var rawKey) &&
            !string.IsNullOrWhiteSpace(rawKey))
        {
            var keyHash = AppDbContext.HashSha256(rawKey.ToString());
            var record = await db.ApiKeys
                .AsNoTracking()
                .FirstOrDefaultAsync(k => k.KeyHash == keyHash && !k.IsRevoked);

            if (record is null)
                return AuthenticateResult.Fail("Invalid API key.");

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, record.OwnerEmail),
                new Claim("api_key_id", record.Id.ToString()),
                new Claim("subscription_plan", record.Plan),
                new Claim(ClaimTypes.Role, "api-client")
            };

            var identity = new ClaimsIdentity(claims, SchemeName);
            return AuthenticateResult.Success(
                new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName));
        }

        // 2. Спрощений заголовок X-Demo-User для швидкої перевірки ролей і тарифів
        if (Request.Headers.TryGetValue("X-Demo-User", out var email) &&
            !string.IsNullOrWhiteSpace(email))
        {
            var user = await db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email.ToString());

            if (user is null)
                return AuthenticateResult.Fail("Unknown demo user.");

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("subscription_plan", user.Plan),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, SchemeName);
            return AuthenticateResult.Success(
                new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName));
        }

        return AuthenticateResult.NoResult();
    }
}
