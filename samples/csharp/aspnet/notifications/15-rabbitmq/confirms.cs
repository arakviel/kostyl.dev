#:package RabbitMQ.Client@7.3.0
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

var url = Environment.GetEnvironmentVariable("RABBITMQ_URL") ?? "amqp://guest:guest@localhost:5672";
var factory = new ConnectionFactory { Uri = new Uri(url) };

await using var connection = await factory.CreateConnectionAsync();
var options = new CreateChannelOptions(
    publisherConfirmationsEnabled: true,
    publisherConfirmationTrackingEnabled: true);
await using var channel = await connection.CreateChannelAsync(options);

await channel.QueueDeclareAsync("emails", durable: true, exclusive: false, autoDelete: false,
    arguments: new Dictionary<string, object?> { ["x-queue-type"] = "quorum" });

async Task Send(string routingKey)
{
    var properties = new BasicProperties { Persistent = true, MessageId = Guid.CreateVersion7().ToString() };
    try
    {
        await channel.BasicPublishAsync("", routingKey, mandatory: true, properties,
            Encoding.UTF8.GetBytes("Підтвердіть email"));
        Console.WriteLine($"{routingKey}: broker підтвердив прийом");
    }
    catch (PublishException ex)
    {
        Console.WriteLine($"{routingKey}: {ex.GetType().Name}, IsReturn = {ex.IsReturn}");
    }
}

await Send("emails");
await Send("emials"); // одрук у назві черги
await channel.QueuePurgeAsync("emails");
