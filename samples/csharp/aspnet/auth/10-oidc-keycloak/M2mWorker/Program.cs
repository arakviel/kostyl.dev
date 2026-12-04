using System.Net.Http.Headers;
using M2mWorker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddEnvironmentVariables()
    .Build();

using var loggerFactory = LoggerFactory.Create(b => b.AddSimpleConsole(o =>
{
    o.SingleLine = true;
    o.TimestampFormat = "HH:mm:ss ";
}));

var kcSection = config.GetSection("Keycloak");
var options = new KeycloakClientOptions(
    TokenEndpoint: kcSection["TokenEndpoint"]!,
    ClientId: kcSection["ClientId"]!,
    ClientSecret: kcSection["ClientSecret"]!,
    Scope: kcSection["Scope"]);

var apiBaseUrl = config["ProtectedApi:BaseUrl"] ?? "http://localhost:5003";

using var httpClient = new HttpClient();
using var tokenService = new KeycloakTokenService(
    httpClient,
    options,
    loggerFactory.CreateLogger<KeycloakTokenService>());

// Перший виклик звертається до Keycloak, другий бере токен із кешу
var token1 = await tokenService.GetAccessTokenAsync();
var token2 = await tokenService.GetAccessTokenAsync();

Console.WriteLine($"Токен взято з кешу при повторному виклику: {token1 == token2}");

using var apiClient = new HttpClient { BaseAddress = new Uri(apiBaseUrl) };
apiClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token1);

var meJson = await apiClient.GetStringAsync("/api/me");
Console.WriteLine("GET /api/me:");
Console.WriteLine(meJson);

var ordersJson = await apiClient.GetStringAsync("/api/orders");
Console.WriteLine("GET /api/orders:");
Console.WriteLine(ordersJson);
