#:property PublishAot=false

// Реєструє «браузери», яких насправді немає: ключі справжні, адреса веде на fake-push-service
using System.Buffers.Text;
using System.Net.Http.Json;
using System.Security.Cryptography;

var api = new HttpClient { BaseAddress = new Uri("http://localhost:5120") };

foreach (var status in new[] { 201, 410, 429 })
{
    using var key = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
    var point = key.ExportParameters(false).Q;
    byte[] publicKey = [0x04, .. point.X!, .. point.Y!];

    var response = await api.PostAsJsonAsync("/push/subscriptions", new
    {
        userId = 2,
        endpoint = $"http://localhost:5121/send/{status}",
        p256dh = Base64Url.EncodeToString(publicKey),
        auth = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(16))
    });
    Console.WriteLine($"/send/{status}: {(int)response.StatusCode}");
}

var stranger = await api.PostAsJsonAsync("/push/subscriptions",
    new { userId = 2, endpoint = "http://localhost:5120/admin", p256dh = "x", auth = "y" });
Console.WriteLine($"чужа адреса: {(int)stranger.StatusCode}");

var created = await api.PostAsJsonAsync("/notifications",
    new { userId = 2, type = "Замовлення", message = "Ваше замовлення відправлено", actionUrl = "/orders/42" });
Console.WriteLine($"нотифікація: {(int)created.StatusCode}");
