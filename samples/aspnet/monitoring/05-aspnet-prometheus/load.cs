// Навантаження на магазин: dotnet run load.cs [замовлень за секунду] [скільки секунд]
#:property PublishAot=false

using System.Net.Http.Json;

var rate = args.Length > 0 ? int.Parse(args[0]) : 20;
var seconds = args.Length > 1 ? int.Parse(args[1]) : 60;

using var http = new HttpClient { BaseAddress = new Uri("http://localhost:5105") };
string[] payments = ["card", "cash", "apple-pay"];
using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1.0 / rate));

Console.WriteLine($"{rate} замовлень за секунду протягом {seconds} с");

for (var sent = 0; sent < rate * seconds && await timer.WaitForNextTickAsync(); sent++)
{
    var order = new
    {
        userId = Random.Shared.Next(1, 100_000),
        payment = payments[Random.Shared.Next(payments.Length)],
        total = Random.Shared.Next(100, 5000),
    };

    _ = http.PostAsJsonAsync("/orders", order);
}
