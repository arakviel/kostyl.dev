// Потік замовлень: dotnet run load.cs [замовлень за секунду] [скільки секунд]
#:property PublishAot=false

using System.Net.Http.Json;

var rate = args.Length > 0 ? int.Parse(args[0]) : 3;
var seconds = args.Length > 1 ? int.Parse(args[1]) : 600;

using var http = new HttpClient { BaseAddress = new Uri("http://localhost:5115") };
using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1.0 / rate));

Console.WriteLine($"{rate} замовлень за секунду протягом {seconds} с");

for (var sent = 0; sent < rate * seconds && await timer.WaitForNextTickAsync(); sent++)
{
    // 85 % успішні, 8 % відмова картки, 4 % банк не відповідає, 3 % некоректна сума.
    var dice = Random.Shared.Next(100);
    var card = dice < 8 ? "4000000000000000" : dice < 12 ? "4000000000009999" : "4111111111111111";
    var total = dice >= 97 ? -1 : Random.Shared.Next(100, 5000);

    _ = http.PostAsJsonAsync("/orders", new { customerId = Random.Shared.Next(1, 500), total, cardNumber = card, items = new[] { "keyboard" } });
}

await Task.Delay(TimeSpan.FromSeconds(3));
