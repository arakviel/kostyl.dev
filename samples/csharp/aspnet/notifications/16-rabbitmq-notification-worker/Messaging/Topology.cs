using RabbitMQ.Client;

namespace Messaging;

public static class Topology
{
    public const string Commands = "notifications";        // direct: що треба зробити
    public const string Events = "notifications.events";   // fanout: що вже сталося
    public const string DeadLetters = "notifications.dlx";
    public const string EmailQueue = "email";
    public const string EmailKey = "email";

    // Оголошення ідемпотентні, тому їх виконує і API, і worker: порядок запуску не важливий
    public static async Task DeclareAsync(IChannel channel, CancellationToken ct = default)
    {
        await channel.ExchangeDeclareAsync(Commands, ExchangeType.Direct, durable: true, cancellationToken: ct);
        await channel.ExchangeDeclareAsync(Events, ExchangeType.Fanout, durable: true, cancellationToken: ct);
        await channel.ExchangeDeclareAsync(DeadLetters, ExchangeType.Fanout, durable: true, cancellationToken: ct);

        var quorum = new Dictionary<string, object?> { ["x-queue-type"] = "quorum" };
        await channel.QueueDeclareAsync("email.dead", durable: true, exclusive: false, autoDelete: false,
            arguments: quorum, cancellationToken: ct);
        await channel.QueueBindAsync("email.dead", DeadLetters, "", cancellationToken: ct);

        await channel.QueueDeclareAsync(EmailQueue, durable: true, exclusive: false, autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-queue-type"] = "quorum",
                ["x-delivery-limit"] = 5,
                ["x-dead-letter-exchange"] = DeadLetters
            }, cancellationToken: ct);
        await channel.QueueBindAsync(EmailQueue, Commands, EmailKey, cancellationToken: ct);
    }
}
