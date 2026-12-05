#:package RabbitMQ.Client@7.3.0
using System.Text;
using RabbitMQ.Client;

var url = Environment.GetEnvironmentVariable("RABBITMQ_URL") ?? "amqp://guest:guest@localhost:5672";
var factory = new ConnectionFactory { Uri = new Uri(url) };

await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync(queue: "emails", durable: true, exclusive: false, autoDelete: false,
    arguments: new Dictionary<string, object?> { ["x-queue-type"] = "quorum" });

for (var i = 1; i <= 3; i++)
{
    var body = Encoding.UTF8.GetBytes($"Лист №{i}");
    await channel.BasicPublishAsync(exchange: "", routingKey: "emails", body: body);
    Console.WriteLine($"Надіслано: Лист №{i}");
}
