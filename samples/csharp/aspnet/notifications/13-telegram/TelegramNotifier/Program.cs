using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Telegram.Bot;
using TelegramNotifier.Data;
using TelegramNotifier.Endpoints;
using TelegramNotifier.Infrastructure;
using TelegramNotifier.Models;
using TelegramNotifier.Notifications;
using TelegramNotifier.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Не задано рядок підключення DefaultConnection.");

builder.Services.AddDbContext<AppDbContext>(opts => opts.UseNpgsql(connectionString));

builder.Services.AddSingleton<ITelegramBotClient>(sp =>
{
    var token = builder.Configuration["Telegram:BotToken"]!;
    var baseUrl = builder.Configuration["Telegram:BaseUrl"];
    var options = string.IsNullOrWhiteSpace(baseUrl)
        ? new TelegramBotClientOptions(token)
        : new TelegramBotClientOptions(token, baseUrl);
    return new TelegramBotClient(options);
});

builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UsePostgreSqlStorage(opts => opts.UseNpgsqlConnection(connectionString)));

builder.Services.AddHangfireServer(opts =>
{
    opts.WorkerCount = 5;
    opts.Queues = ["default", "campaigns"];
});

builder.Services.AddScoped<ITelegramNotificationService, TelegramNotificationService>();
builder.Services.AddScoped<CampaignOrchestrator>();

// Порядок реєстрації каналів для Strategy + PriorityFirst
builder.Services.AddScoped<INotificationChannel, TelegramChannel>();
builder.Services.AddScoped<INotificationChannel, EmailChannel>();
builder.Services.AddScoped<INotificationChannel, PushChannel>();
builder.Services.AddScoped<INotificationChannel, SmsChannel>();
builder.Services.AddScoped<ChannelDispatcher>();
builder.Services.AddScoped<EventNotificationService>();

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();

    if (!await db.Users.AnyAsync())
    {
        for (var i = 1; i <= 25; i++)
        {
            db.Users.Add(new AppUser
            {
                Name = $"Користувач {i}",
                Email = $"user{i}@example.com",
                Phone = i == 1 ? "+380501234567" : null,
                // ChatId 1002 імітуватиме 403 (блокування бота), 1003 — тимчасовий 429
                TelegramChatId = 1000 + i,
                IsTelegramEnabled = true,
                IsEmailEnabled = true,
                IsPushEnabled = i % 2 == 0,
                IsSmsEnabled = i == 1
            });
        }
        await db.SaveChangesAsync();
    }
}

app.MapOpenApi();
app.MapScalarApiReference();
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = app.Environment.IsDevelopment() ? [] : [new RoleBasedDashboardAuthFilter()]
});

app.MapNotificationEndpoints();
app.MapCampaignEndpoints();

app.Run();
