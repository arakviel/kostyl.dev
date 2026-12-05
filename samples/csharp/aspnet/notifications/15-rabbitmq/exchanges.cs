#:package RabbitMQ.Client@7.3.0
using System.Text;
using RabbitMQ.Client;

var url = Environment.GetEnvironmentVariable("RABBITMQ_URL") ?? "amqp://guest:guest@localhost:5672";
var factory = new ConnectionFactory { Uri = new Uri(url) };

await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

async Task<string> Queue(string name)
{
    await channel.QueueDeclareAsync(name, durable: false, exclusive: true, autoDelete: true);
    return name;
}

async Task Show(params string[] queues)
{
    await Task.Delay(300);
    foreach (var queue in queues)
    {
        var received = new List<string>();
        while (await channel.BasicGetAsync(queue, autoAck: true) is { } m)
            received.Add(m.RoutingKey);
        Console.WriteLine($"  {queue,-14} <- {(received.Count == 0 ? "-" : string.Join(", ", received))}");
    }
}

Task Publish(string exchange, string key) =>
    channel.BasicPublishAsync(exchange, key, Encoding.UTF8.GetBytes(key)).AsTask();

// direct: ключ повідомлення має точно збігтися з ключем binding
await channel.ExchangeDeclareAsync("demo.direct", ExchangeType.Direct, autoDelete: true);
await channel.QueueBindAsync(await Queue("d.email"), "demo.direct", "email");
await channel.QueueBindAsync(await Queue("d.sms"), "demo.direct", "sms");
await Publish("demo.direct", "email");
await Publish("demo.direct", "sms");
await Publish("demo.direct", "email");
await Publish("demo.direct", "push");
Console.WriteLine("direct: опубліковано email, sms, email, push");
await Show("d.email", "d.sms");

// fanout: копію отримують усі прив'язані черги, ключ ігнорується
await channel.ExchangeDeclareAsync("demo.fanout", ExchangeType.Fanout, autoDelete: true);
await channel.QueueBindAsync(await Queue("f.email"), "demo.fanout", "");
await channel.QueueBindAsync(await Queue("f.audit"), "demo.fanout", "");
await Publish("demo.fanout", "order.paid");
Console.WriteLine("fanout: опубліковано order.paid");
await Show("f.email", "f.audit");

// topic: ключ порівнюється з шаблоном, * - одне слово, # - будь-яка кількість
await channel.ExchangeDeclareAsync("demo.topic", ExchangeType.Topic, autoDelete: true);
await channel.QueueBindAsync(await Queue("t.orders"), "demo.topic", "order.*");
await channel.QueueBindAsync(await Queue("t.failed"), "demo.topic", "*.failed");
await channel.QueueBindAsync(await Queue("t.all"), "demo.topic", "#");
await Publish("demo.topic", "order.paid");
await Publish("demo.topic", "order.failed");
await Publish("demo.topic", "email.failed");
await Publish("demo.topic", "order.item.added");
Console.WriteLine("topic: опубліковано order.paid, order.failed, email.failed, order.item.added");
await Show("t.orders", "t.failed", "t.all");
