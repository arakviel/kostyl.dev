#:package RabbitMQ.Client@7.3.0
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

var url = Environment.GetEnvironmentVariable("RABBITMQ_URL") ?? "amqp://guest:guest@localhost:5672";
var factory = new ConnectionFactory { Uri = new Uri(url) };
ushort prefetch = args.Length > 0 ? ushort.Parse(args[0]) : (ushort)1;

await using var connection = await factory.CreateConnectionAsync();
await using var publisher = await connection.CreateChannelAsync();
await publisher.QueueDeclareAsync("reports", durable: true, exclusive: false, autoDelete: false,
    arguments: new Dictionary<string, object?> { ["x-queue-type"] = "quorum" });
await publisher.QueuePurgeAsync("reports");

var handled = new Dictionary<string, int> { ["швидкий"] = 0, ["повільний"] = 0 };
var total = 0;
var done = new TaskCompletionSource();

async Task StartWorker(string name, int delayMs)
{
    var channel = await connection.CreateChannelAsync();
    await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: prefetch, global: false);
    var consumer = new AsyncEventingBasicConsumer(channel);
    consumer.ReceivedAsync += async (_, ea) =>
    {
        await Task.Delay(delayMs);
        await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
        handled[name]++;
        if (Interlocked.Increment(ref total) == 20) done.TrySetResult();
    };
    await channel.BasicConsumeAsync("reports", autoAck: false, consumer: consumer);
}

await StartWorker("швидкий", 100);
await StartWorker("повільний", 500);

var watch = System.Diagnostics.Stopwatch.StartNew();
for (var i = 1; i <= 20; i++)
    await publisher.BasicPublishAsync("", "reports", Encoding.UTF8.GetBytes($"Звіт №{i}"));

await done.Task;
Console.WriteLine($"prefetch = {prefetch}");
foreach (var (name, count) in handled) Console.WriteLine($"{name}: {count}");
Console.WriteLine($"час: {watch.Elapsed.TotalSeconds:F1} с");
