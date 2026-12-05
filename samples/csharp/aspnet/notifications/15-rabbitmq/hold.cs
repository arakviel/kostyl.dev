#:package RabbitMQ.Client@7.3.0
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

var url = Environment.GetEnvironmentVariable("RABBITMQ_URL") ?? "amqp://guest:guest@localhost:5672";
var factory = new ConnectionFactory { Uri = new Uri(url), ClientProvidedName = "email-worker" };

await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();
await channel.QueueDeclareAsync("emails", durable: true, exclusive: false, autoDelete: false,
    arguments: new Dictionary<string, object?> { ["x-queue-type"] = "quorum" });
await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 2, global: false);

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += (_, args) =>
{
    Console.WriteLine($"Отримано: {Encoding.UTF8.GetString(args.Body.Span)} (без ack)");
    return Task.CompletedTask;
};
await channel.BasicConsumeAsync("emails", autoAck: false, consumer);

Console.WriteLine("Тримаю повідомлення непідтвердженими. Ctrl+C для виходу.");
await Task.Delay(Timeout.Infinite);
