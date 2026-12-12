using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;
using SmsNotifier.Endpoints;
using SmsNotifier.Models;
using SmsNotifier.Sms;
using SmsNotifier.Sms.AlphaSms;
using SmsNotifier.Sms.TurboSms;
using SmsNotifier.Sms.Twilio;
using Twilio.Clients;
using Twilio.Http;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=sms.db"));
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOptions<SmsOptions>()
    .BindConfiguration("Sms")
    .ValidateDataAnnotations()
    .ValidateOnStart();

// TurboSMS: ключ передається в заголовку Authorization
builder.Services.AddHttpClient<TurboSmsSender>((services, http) =>
{
    var turbo = services.GetRequiredService<IOptions<SmsOptions>>().Value.TurboSms;
    http.BaseAddress = new Uri(turbo.BaseUrl);
    http.DefaultRequestHeaders.Authorization = new("Bearer", turbo.Token);
});

// AlphaSMS: ключ передається в тілі запиту
builder.Services.AddHttpClient<AlphaSmsSender>((services, http) =>
    http.BaseAddress = new Uri(services.GetRequiredService<IOptions<SmsOptions>>().Value.AlphaSms.BaseUrl));

// Twilio: офіційний SDK поверх HttpClient із фабрики
builder.Services.AddHttpClient("twilio")
    .ConfigureAdditionalHttpMessageHandlers((handlers, services) =>
    {
        var baseUrl = services.GetRequiredService<IOptions<SmsOptions>>().Value.Twilio.BaseUrl;
        if (!string.IsNullOrEmpty(baseUrl))
            handlers.Add(new RedirectHandler(new Uri(baseUrl)));
    });
builder.Services.AddTransient<ITwilioRestClient>(services =>
{
    var twilio = services.GetRequiredService<IOptions<SmsOptions>>().Value.Twilio;
    var http = services.GetRequiredService<IHttpClientFactory>().CreateClient("twilio");
    return new TwilioRestClient(twilio.AccountSid, twilio.AuthToken, httpClient: new SystemNetHttpClient(http));
});
builder.Services.AddTransient<TwilioSmsSender>();

// Один інтерфейс, три реалізації: вибір за ключем
builder.Services.AddKeyedTransient<ISmsSender>("turbosms", (s, _) => s.GetRequiredService<TurboSmsSender>());
builder.Services.AddKeyedTransient<ISmsSender>("alphasms", (s, _) => s.GetRequiredService<AlphaSmsSender>());
builder.Services.AddKeyedTransient<ISmsSender>("twilio", (s, _) => s.GetRequiredService<TwilioSmsSender>());

// Не більше кількох SMS на один номер за 10 хвилин
builder.Services.AddSingleton<PartitionedRateLimiter<string>>(services =>
{
    var limit = services.GetRequiredService<IOptions<SmsOptions>>().Value.MaxPerPhonePer10Minutes;
    return PartitionedRateLimiter.Create<string, string>(phone =>
        RateLimitPartition.GetSlidingWindowLimiter(phone, _ => new SlidingWindowRateLimiterOptions
        {
            PermitLimit = limit, Window = TimeSpan.FromMinutes(10), SegmentsPerWindow = 10, QueueLimit = 0
        }));
});

builder.Services.AddHostedService<SmsDeliveryService>();
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

app.MapOpenApi();
app.MapScalarApiReference();
app.MapSmsEndpoints();
app.MapWebhookEndpoints();

app.Run();
