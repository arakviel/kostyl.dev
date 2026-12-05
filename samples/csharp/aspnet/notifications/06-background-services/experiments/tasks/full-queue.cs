using System.Threading.Channels;

var channel = Channel.CreateBounded<int>(new BoundedChannelOptions(2)
{
    FullMode = BoundedChannelFullMode.Wait
});

for (var i = 1; i <= 3; i++)
    Console.WriteLine($"TryWrite({i}): {channel.Writer.TryWrite(i)}");

var pending = channel.Writer.WriteAsync(3).AsTask();
Console.WriteLine($"WriteAsync(3) завершився: {pending.IsCompleted}");

channel.Reader.TryRead(out var first);
await pending;
Console.WriteLine($"Прочитано {first}, у черзі: {channel.Reader.Count}");
