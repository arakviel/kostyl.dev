// Потік замовлень: dotnet run load.cs [за секунду] [скільки секунд]
#:property PublishAot=false

var rate = args.Length > 0 ? int.Parse(args[0]) : 5;
var seconds = args.Length > 1 ? int.Parse(args[1]) : 900;

using var http = new HttpClient { BaseAddress = new Uri("http://localhost:5118") };
using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1.0 / rate));

Console.WriteLine($"{rate} замовлень за секунду протягом {seconds} с");

for (var sent = 0; sent < rate * seconds && await timer.WaitForNextTickAsync(); sent++)
{
    // Поки магазин зупинений, запити падають: це очікувано, генератор працює далі.
    _ = http.PostAsync("/orders", null).ContinueWith(task => _ = task.Exception);
}

await Task.Delay(TimeSpan.FromSeconds(3));
