#:package RabbitMQ.Client@7.3.0
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

var url = Environment.GetEnvironmentVariable("RABBITMQ_URL") ?? "amqp://guest:guest@localhost:5672";
var factory = new ConnectionFactory { Uri = new Uri(url) };

await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync(queue: "emails", durable: true, exclusive: false, autoDelete: false,
    arguments: new Dictionary<string, object?> { ["x-queue-type"] = "quorum" });

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += async (sender, args) =>
{
    var text = Encoding.UTF8.GetString(args.Body.Span);
    Console.WriteLine($"Отримано: {text}");
    await Task.Delay(200); // імітація відправки листа
    await channel.BasicAckAsync(args.DeliveryTag, multiple: false);
};

await channel.BasicConsumeAsync(queue: "emails", autoAck: false, consumer: consumer);

Console.WriteLine("Очікую повідомлення. Ctrl+C для виходу.");
var stop = new TaskCompletionSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; stop.TrySetResult(); };
await stop.Task;
