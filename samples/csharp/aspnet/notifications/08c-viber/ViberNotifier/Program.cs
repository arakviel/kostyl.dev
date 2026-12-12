using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;
using ViberNotifier.Endpoints;
using ViberNotifier.Models;
using ViberNotifier.Viber;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=viber.db"));
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOptions<ViberOptions>()
    .BindConfiguration("Viber")
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddHttpClient<TurboViberSender>((services, http) =>
{
    var turbo = services.GetRequiredService<IOptions<ViberOptions>>().Value.TurboSms;
    http.BaseAddress = new Uri(turbo.BaseUrl);
    http.DefaultRequestHeaders.Authorization = new("Bearer", turbo.Token);
});
builder.Services.AddHttpClient<AlphaViberSender>((services, http) =>
    http.BaseAddress = new Uri(services.GetRequiredService<IOptions<ViberOptions>>().Value.AlphaSms.BaseUrl));
builder.Services.AddHttpClient<BotApi>((services, http) =>
{
    var bot = services.GetRequiredService<IOptions<ViberOptions>>().Value.Bot;
    http.BaseAddress = new Uri(bot.BaseUrl);
    http.DefaultRequestHeaders.Add("X-Viber-Auth-Token", bot.AuthToken);
});

builder.Services.AddKeyedTransient<IViberSender>("turbosms", (s, _) => s.GetRequiredService<TurboViberSender>());
builder.Services.AddKeyedTransient<IViberSender>("alphasms", (s, _) => s.GetRequiredService<AlphaViberSender>());
builder.Services.AddKeyedTransient<IViberSender>("bot", (s, _) => s.GetRequiredService<BotApi>());

builder.Services.AddHostedService<DeliveryService>();
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

app.MapOpenApi();
app.MapScalarApiReference();
app.MapBusinessEndpoints();
app.MapBotEndpoints();
app.MapViberCallbacks();
app.MapAggregatorReports();

app.Run();
