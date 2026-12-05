using Lib.Net.Http.WebPush;
using Lib.Net.Http.WebPush.Authentication;
using Microsoft.EntityFrameworkCore;
using NotificationsDemo.Endpoints;
using NotificationsDemo.Models;
using NotificationsDemo.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=notifications.db"));
builder.Services.AddSingleton<NotificationBroadcaster>();

builder.Services.AddSingleton<PushEndpointPolicy>();
builder.Services.AddScoped<WebPushSender>();

// Типізований HttpClient: фабрика керує з'єднаннями до push service
builder.Services.AddHttpClient<PushServiceClient>()
    .AddTypedClient((http, services) =>
    {
        var vapid = services.GetRequiredService<IConfiguration>().GetSection("Vapid");

        return new PushServiceClient(http)
        {
            DefaultAuthentication = new VapidAuthentication(
                vapid["PublicKey"] ?? throw new InvalidOperationException("Не задано Vapid:PublicKey"),
                vapid["PrivateKey"] ?? throw new InvalidOperationException("Не задано Vapid:PrivateKey"))
            {
                Subject = vapid["Subject"]
            }
        };
    });

builder.Services.AddHostedService<PushDeliveryService>();

builder.Services.AddOpenApi();
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);
builder.Logging.AddFilter("System.Net.Http", LogLevel.Warning);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.MapOpenApi();
app.MapScalarApiReference();
app.MapNotificationEndpoints();
app.MapPushEndpoints();

app.UseDefaultFiles();
app.UseStaticFiles();

app.Run();
