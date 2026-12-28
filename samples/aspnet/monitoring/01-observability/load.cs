// Навантаження на магазин: dotnet run load.cs [кількість запитів]
#:property PublishAot=false

using System.Diagnostics;
using System.Net.Http.Json;

var count = args.Length > 0 ? int.Parse(args[0]) : 200;
using var http = new HttpClient { BaseAddress = new Uri("http://localhost:5080") };
var random = new Random(1);

for (var i = 1; i <= count; i++)
{
    // Кожен п'ятий запит іде від постійного клієнта.
    var customerId = i % 5 == 0 ? random.Next(1, 11) : random.Next(11, 201);
    var watch = Stopwatch.StartNew();
    using var response = await http.PostAsJsonAsync("/checkout", new { customerId, productId = random.Next(1, 4) });
    Console.WriteLine($"{i,4}  customer {customerId,3}  {(int)response.StatusCode}  {watch.ElapsedMilliseconds,5} ms");
}
