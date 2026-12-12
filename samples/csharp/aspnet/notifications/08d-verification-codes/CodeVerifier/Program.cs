using System.Text.Json;
using System.Text.Json.Serialization;
using CodeVerifier.Endpoints;
using CodeVerifier.Gateway;
using CodeVerifier.Models;
using CodeVerifier.Verification;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=codes.db"));
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));

builder.Services.AddOptions<GatewayOptions>()
    .BindConfiguration("TelegramGateway")
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddHttpClient<GatewayClient>((services, http) =>
{
    var options = services.GetRequiredService<IOptions<GatewayOptions>>().Value;
    http.BaseAddress = new Uri(options.BaseUrl);
    http.DefaultRequestHeaders.Authorization = new("Bearer", options.Token);
    http.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddHttpClient<SmsFallback>(http =>
    http.BaseAddress = new Uri(builder.Configuration["Sms:BaseUrl"]!));

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapOpenApi();
app.MapScalarApiReference();
app.MapVerification();
app.MapGatewayReports();

app.Run();
