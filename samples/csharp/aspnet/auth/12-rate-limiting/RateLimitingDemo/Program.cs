using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using RateLimitingDemo;
using RateLimitingDemo.Auth;

var builder = WebApplication.CreateBuilder(args);

var dbPath = builder.Configuration["DatabasePath"] ?? "rate-limiting-demo.db";
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite($"Data Source={dbPath}"));

builder.Services
    .AddAuthentication(DemoAuthHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, DemoAuthHandler>(
        DemoAuthHandler.SchemeName, _ => { });
builder.Services.AddAuthorization();

var internalServiceToken =
    builder.Configuration["InternalServiceToken"] ?? "demo-internal-secret-2026";

builder.Services.AddRateLimiter(options =>
{
    // За замовчуванням ASP.NET Core повертає 503 — для rate limiting стандартний код 429
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // Глобальний запобіжник: працює для всіх запитів до перевірки політик ендпоінта
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
    {
        var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: $"global:{ip}",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 200,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            });
    });

    // 1. Fixed Window: простий лічильник на фіксоване вікно
    options.AddFixedWindowLimiter("fixed", limiter =>
    {
        limiter.PermitLimit = 5;
        limiter.Window = TimeSpan.FromSeconds(10);
        limiter.QueueLimit = 0;
    });

    // 1b. Fixed Window з чергою (Throttling замість миттєвого 429)
    options.AddFixedWindowLimiter("fixed-throttled", limiter =>
    {
        limiter.PermitLimit = 3;
        limiter.Window = TimeSpan.FromSeconds(5);
        limiter.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiter.QueueLimit = 2;
    });

    // 2. Sliding Window: вікно розбите на сегменти
    options.AddSlidingWindowLimiter("sliding", limiter =>
    {
        limiter.PermitLimit = 6;
        limiter.Window = TimeSpan.FromSeconds(12);
        limiter.SegmentsPerWindow = 4; // 4 сегменти по 3 секунди
        limiter.QueueLimit = 0;
    });

    // 3. Token Bucket: допускає короткий burst, далі рівномірне поповнення
    options.AddTokenBucketLimiter("token", limiter =>
    {
        limiter.TokenLimit = 5;
        limiter.TokensPerPeriod = 2;
        limiter.ReplenishmentPeriod = TimeSpan.FromSeconds(5);
        limiter.AutoReplenishment = true;
        limiter.QueueLimit = 0;
    });

    // 4. Concurrency: обмежує кількість одночасно активних запитів
    options.AddConcurrencyLimiter("concurrency", limiter =>
    {
        limiter.PermitLimit = 2;
        limiter.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiter.QueueLimit = 1;
    });

    // 5. Partitioned per-IP: кожен клієнт має власний лічильник
    options.AddPolicy("per-ip", httpContext =>
    {
        var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetSlidingWindowLimiter(
            partitionKey: $"ip:{ip}",
            factory: _ => new SlidingWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromSeconds(30),
                SegmentsPerWindow = 3,
                QueueLimit = 0
            });
    });

    // 6. Адаптивна політика: API Key, авторизований користувач (за тарифом) або анонімний IP
    options.AddPolicy("adaptive", httpContext =>
    {
        var user = httpContext.User;

        if (user.Identity?.IsAuthenticated == true)
        {
            var plan = user.FindFirst("subscription_plan")?.Value ?? "free";
            var apiKeyId = user.FindFirst("api_key_id")?.Value;
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown";

            if (plan == "enterprise")
                return RateLimitPartition.GetNoLimiter($"enterprise:{userId}");

            var key = apiKeyId is not null
                ? $"apikey:{apiKeyId}"
                : $"user:{userId}";

            var limit = plan == "pro" ? 15 : 5;

            return RateLimitPartition.GetTokenBucketLimiter(
                partitionKey: key,
                factory: _ => new TokenBucketRateLimiterOptions
                {
                    TokenLimit = limit,
                    TokensPerPeriod = Math.Max(1, limit / 3),
                    ReplenishmentPeriod = TimeSpan.FromSeconds(10),
                    AutoReplenishment = true,
                    QueueLimit = 0
                });
        }

        var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: $"anon:{ip}",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 3,
                Window = TimeSpan.FromSeconds(15),
                QueueLimit = 0
            });
    });

    // 7. Суворий захист auth-ендпоінтів від brute-force
    options.AddPolicy("auth-login", httpContext =>
    {
        var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: $"login:{ip}",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(15),
                QueueLimit = 0
            });
    });

    // 8. Whitelist / Bypass: адміни та внутрішні сервіси без обмежень
    options.AddPolicy("smart-bypass", httpContext =>
    {
        if (httpContext.User.IsInRole("admin"))
            return RateLimitPartition.GetNoLimiter("role:admin");

        if (httpContext.Request.Headers.TryGetValue("X-Internal-Token", out var headerToken) &&
            FixedTimeEquals(headerToken.ToString(), internalServiceToken))
        {
            return RateLimitPartition.GetNoLimiter("internal-service");
        }

        var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: $"std:{ip}",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 3,
                Window = TimeSpan.FromSeconds(15),
                QueueLimit = 0
            });
    });

    // Стандартна відповідь 429 із заголовком Retry-After та ProblemDetails-подібним JSON
    options.OnRejected = async (context, cancellationToken) =>
    {
        var response = context.HttpContext.Response;
        response.StatusCode = StatusCodes.Status429TooManyRequests;
        response.ContentType = "application/problem+json";

        int? retryAfterSeconds = null;
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            retryAfterSeconds = Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds));
            response.Headers.RetryAfter =
                retryAfterSeconds.Value.ToString(CultureInfo.InvariantCulture);
        }

        await response.WriteAsJsonAsync(new
        {
            type = "https://www.rfc-editor.org/rfc/rfc6585#section-4",
            title = "Too Many Requests",
            status = StatusCodes.Status429TooManyRequests,
            detail = "Перевищено ліміт запитів. Повторіть спробу пізніше.",
            retryAfterSeconds
        }, cancellationToken);
    };
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    AppDbContext.Seed(db);
}

// Порядок middleware: UseRateLimiter() має стояти ПІСЛЯ UseAuthentication/UseAuthorization,
// інакше HttpContext.User буде порожнім усередині політик per-user.
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .DisableRateLimiting();

app.MapGet("/api/fixed", () => Results.Ok(new
    {
        algorithm = "fixed-window",
        time = DateTimeOffset.UtcNow.ToString("HH:mm:ss.fff")
    }))
    .RequireRateLimiting("fixed");

app.MapGet("/api/throttled", () => Results.Ok(new
    {
        algorithm = "fixed-window-throttled",
        time = DateTimeOffset.UtcNow.ToString("HH:mm:ss.fff")
    }))
    .RequireRateLimiting("fixed-throttled");

app.MapGet("/api/sliding", () => Results.Ok(new
    {
        algorithm = "sliding-window",
        time = DateTimeOffset.UtcNow.ToString("HH:mm:ss.fff")
    }))
    .RequireRateLimiting("sliding");

app.MapGet("/api/token", () => Results.Ok(new
    {
        algorithm = "token-bucket",
        time = DateTimeOffset.UtcNow.ToString("HH:mm:ss.fff")
    }))
    .RequireRateLimiting("token");

app.MapGet("/api/heavy", async (CancellationToken ct) =>
    {
        await Task.Delay(TimeSpan.FromMilliseconds(1200), ct);
        return Results.Ok(new
        {
            algorithm = "concurrency",
            finishedAt = DateTimeOffset.UtcNow.ToString("HH:mm:ss.fff")
        });
    })
    .RequireRateLimiting("concurrency");

app.MapGet("/api/catalog", () => Results.Ok(new
    {
        items = new[] { "Ноутбук", "Клавіатура", "Монітор" }
    }))
    .RequireRateLimiting("per-ip");

app.MapGet("/api/adaptive", (HttpContext ctx) => Results.Ok(new
    {
        authenticated = ctx.User.Identity?.IsAuthenticated ?? false,
        user = ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "anonymous",
        plan = ctx.User.FindFirst("subscription_plan")?.Value ?? "anonymous",
        apiKeyId = ctx.User.FindFirst("api_key_id")?.Value
    }))
    .RequireRateLimiting("adaptive");

app.MapGet("/api/internal-check", (HttpContext ctx) => Results.Ok(new
    {
        role = ctx.User.FindFirst(ClaimTypes.Role)?.Value ?? "none",
        time = DateTimeOffset.UtcNow.ToString("HH:mm:ss.fff")
    }))
    .RequireRateLimiting("smart-bypass");

app.MapPost("/auth/login", async (LoginRequest req, AppDbContext db) =>
    {
        var user = await db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == req.Email);

        if (user is null || user.PasswordHash != AppDbContext.HashSha256(req.Password))
            return Results.Unauthorized();

        return Results.Ok(new { message = "Logged in.", plan = user.Plan });
    })
    .RequireRateLimiting("auth-login");

app.Run();

static bool FixedTimeEquals(string actual, string expected)
{
    var a = Encoding.UTF8.GetBytes(actual);
    var b = Encoding.UTF8.GetBytes(expected);
    return a.Length == b.Length && CryptographicOperations.FixedTimeEquals(a, b);
}

public partial class Program;
