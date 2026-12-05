#:package RabbitMQ.Client@7.3.0
using System.Text;
using RabbitMQ.Client;

var url = Environment.GetEnvironmentVariable("RABBITMQ_URL") ?? "amqp://guest:guest@localhost:5672";
var factory = new ConnectionFactory { Uri = new Uri(url) };

await using var connection = await factory.CreateConnectionAsync();
await using (var setup = await connection.CreateChannelAsync())
{
    await setup.QueueDeclareAsync("payments", durable: true, exclusive: false, autoDelete: false,
        arguments: new Dictionary<string, object?> { ["x-queue-type"] = "quorum" });
    await setup.QueuePurgeAsync("payments");
    await setup.BasicPublishAsync("", "payments", Encoding.UTF8.GetBytes("Чек про оплату"));
}

// Перший worker бере повідомлення і «падає», не підтвердивши його
await using (var first = await connection.CreateChannelAsync())
{
    var message = await first.BasicGetAsync("payments", autoAck: false);
    Console.WriteLine($"worker 1: отримав, redelivered = {message!.Redelivered}");
    Console.WriteLine("worker 1: впав без ack");
}

await Task.Delay(500);

await using (var second = await connection.CreateChannelAsync())
{
    var message = await second.BasicGetAsync("payments", autoAck: false);
    Console.WriteLine($"worker 2: отримав, redelivered = {message!.Redelivered}");
    await second.BasicAckAsync(message.DeliveryTag, multiple: false);
    Console.WriteLine("worker 2: ack");
    var empty = await second.BasicGetAsync("payments", autoAck: false);
    Console.WriteLine($"у черзі щось лишилось: {empty is not null}");
}
