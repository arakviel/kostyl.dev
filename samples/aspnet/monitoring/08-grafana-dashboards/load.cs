// Навантаження на обидві копії: dotnet run load.cs [замовлень за секунду] [скільки секунд]
// Товари читають удвічі частіше, ніж роблять замовлення.
#:property PublishAot=false

using System.Net.Http.Json;

var rate = args.Length > 0 ? int.Parse(args[0]) : 20;
var seconds = args.Length > 1 ? int.Parse(args[1]) : 600;

string[] hosts = ["http://localhost:5109", "http://localhost:5110"];
string[] payments = ["card", "cash", "apple-pay"];
using var http = new HttpClient();
using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1.0 / (rate * 3)));

Console.WriteLine($"{rate} замовлень і {rate * 2} читань за секунду протягом {seconds} с");

for (var sent = 0; sent < rate * 3 * seconds && await timer.WaitForNextTickAsync(); sent++)
{
    var host = hosts[Random.Shared.Next(hosts.Length)];
    _ = sent % 3 == 0
        ? http.PostAsJsonAsync($"{host}/orders", new
        {
            userId = Random.Shared.Next(1, 100_000),
            payment = payments[Random.Shared.Next(payments.Length)],
            total = Random.Shared.Next(100, 5000),
        })
        : (Task)http.GetAsync($"{host}/products");
}

await Task.Delay(TimeSpan.FromSeconds(1));
