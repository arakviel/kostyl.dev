#:property PublishAot=false

// Які адреси підписки приймає сервер
using System.Net.Http.Json;

var api = new HttpClient { BaseAddress = new Uri("http://localhost:5120") };

string[] endpoints =
[
    "https://fcm.googleapis.com/fcm/send/abc",
    "http://fcm.googleapis.com/fcm/send/abc",
    "https://fcm.googleapis.com.evil.example/send/abc",
    "https://db5p.notify.windows.com/w/abc",
    "http://169.254.169.254/latest/meta-data",
];

foreach (var endpoint in endpoints)
{
    var response = await api.PostAsJsonAsync("/push/subscriptions",
        new { userId = 3, endpoint, p256dh = "key", auth = "secret" });
    Console.WriteLine($"{(int)response.StatusCode}  {endpoint}");
}
