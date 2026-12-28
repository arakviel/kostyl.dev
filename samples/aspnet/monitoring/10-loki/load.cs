// Потік замовлень із різними наслідками: dotnet run load.cs [замовлень за секунду] [скільки секунд]
#:property PublishAot=false

using System.Net.Http.Json;

var rate = args.Length > 0 ? int.Parse(args[0]) : 5;
var seconds = args.Length > 1 ? int.Parse(args[1]) : 600;

using var http = new HttpClient { BaseAddress = new Uri("http://localhost:5112") };
using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1.0 / rate));

Console.WriteLine($"{rate} замовлень за секунду протягом {seconds} с");

for (var sent = 0; sent < rate * seconds && await timer.WaitForNextTickAsync(); sent++)
{
    // 80 % звичайні, 10 % великі, 7 % відмова картки, 3 % некоректна сума.
    var dice = Random.Shared.Next(100);
    var total = dice < 3 ? -1 : dice < 13 ? Random.Shared.Next(5001, 20000) : Random.Shared.Next(100, 5000);
    var card = dice is >= 13 and < 20 ? "4000000000000000" : "4111111111111111";
    var id = Random.Shared.Next(1, 500);

    _ = http.PostAsJsonAsync("/orders", new
    {
        customer = new { id, email = $"user{id}@example.com", cardNumber = card },
        total,
        items = new[] { "keyboard" },
    });
}

await Task.Delay(TimeSpan.FromSeconds(1));
