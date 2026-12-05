#:package Microsoft.AspNetCore.SignalR.Client@10.0.0
#:property PublishAot=false
using Microsoft.AspNetCore.SignalR.Client;

await using var hub = new HubConnectionBuilder()
    .WithUrl("http://localhost:5080/hubs/notifications")
    .WithAutomaticReconnect()
    .Build();

hub.On<EmailSent>("emailSent", e =>
    Console.WriteLine($"лист #{e.NotificationId} надіслано, worker: {e.SentBy}"));

await hub.StartAsync();
Console.WriteLine("Підключено до hub. Ctrl+C для виходу.");
await Task.Delay(Timeout.Infinite);

record EmailSent(Guid MessageId, int NotificationId, string SentBy, DateTime SentAt);
