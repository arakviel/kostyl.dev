#:package RabbitMQ.Client@7.3.0
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

var url = Environment.GetEnvironmentVariable("RABBITMQ_URL") ?? "amqp://guest:guest@localhost:5672";
var factory = new ConnectionFactory { Uri = new Uri(url) };

await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

await channel.QueueDeleteAsync("sms");
await channel.QueueDeleteAsync("sms.dead");

await channel.ExchangeDeclareAsync("sms.dlx", ExchangeType.Fanout, durable: true);
await channel.QueueDeclareAsync("sms.dead", durable: true, exclusive: false, autoDelete: false,
    arguments: new Dictionary<string, object?> { ["x-queue-type"] = "quorum" });
await channel.QueueBindAsync("sms.dead", "sms.dlx", "");

await channel.QueueDeclareAsync("sms", durable: true, exclusive: false, autoDelete: false,
    arguments: new Dictionary<string, object?>
    {
        ["x-queue-type"] = "quorum",
        ["x-delivery-limit"] = 3,
        ["x-dead-letter-exchange"] = "sms.dlx"
    });

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += async (_, ea) =>
{
    var headers = ea.BasicProperties.Headers;
    var count = headers is not null && headers.TryGetValue("x-delivery-count", out var v) ? v : 0;
    Console.WriteLine($"спроба: x-delivery-count = {count} -> помилка провайдера");
    await channel.BasicRejectAsync(ea.DeliveryTag, requeue: true);
};

await channel.BasicPublishAsync("", "sms", Encoding.UTF8.GetBytes("Код 4821"));
await channel.BasicConsumeAsync("sms", autoAck: false, consumer: consumer);
await Task.Delay(2000);

if (args.Contains("--keep")) return; // залишити повідомлення в sms.dead для перегляду в UI

var dead = await channel.BasicGetAsync("sms.dead", autoAck: true);
if (dead is null) { Console.WriteLine("sms.dead порожня"); return; }
Console.WriteLine($"sms.dead: {Encoding.UTF8.GetString(dead.Body.Span)}");
var reason = (byte[])dead.BasicProperties.Headers!["x-first-death-reason"]!;
Console.WriteLine($"причина: {Encoding.UTF8.GetString(reason)}");
