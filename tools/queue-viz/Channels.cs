// Операції виконуються над справжнім каналом; вміст буфера ведеться поряд
// і після кожного кроку звіряється з Reader.Count та з тим, що канал віддає.
using System.Threading.Channels;

namespace QueueViz;

public static class Channels
{
    private const string WaitCode = """
        var channel = Channel.CreateBounded<int>(3);

        async Task Produce()
        {
            for (int i = 1; i <= 5; i++)
            {
                await channel.Writer.WriteAsync(i);
            }

            channel.Writer.Complete();
        }

        async Task Consume()
        {
            await foreach (int item in channel.Reader.ReadAllAsync())
            {
                await Process(item);    // повільніше за виробника
            }
        }
        """;

    public static Scene Wait()
    {
        var r = new Recorder("wait", "Wait", "channel",
            "Один із можливих сценаріїв: споживач повільніший за виробника. Справжній порядок залежить від планувальника.", WaitCode);
        Channel<int> channel = Channel.CreateBounded<int>(3);
        var items = new List<int>();
        int? consuming = null;

        ChannelView View(string producer, int? value)
        {
            if (channel.Reader.Count != items.Count)
            {
                throw new InvalidOperationException($"wait: у каналі {channel.Reader.Count}, очікувано {items.Count}");
            }

            return new ChannelView(3, [.. items], producer, value, consuming, null);
        }

        void Take()
        {
            if (!channel.Reader.TryRead(out int item) || item != items[0])
            {
                throw new InvalidOperationException("wait: канал віддав не найстаріший елемент");
            }

            items.RemoveAt(0);
            consuming = item;
        }

        r.Add("CreateBounded<int>(3)", "Канал на три елементи. FullMode за замовчуванням — Wait.", View("writing", null));

        for (int i = 1; i <= 5; i++)
        {
            ValueTask write = channel.Writer.WriteAsync(i);

            if (write.IsCompleted)
            {
                items.Add(i);
                r.Add("WriteAsync(i)", $"Місце є: WriteAsync({i}) завершується одразу.", View("writing", i));
                continue;
            }

            r.Add("WriteAsync(i)", $"Канал повний: WriteAsync({i}) не завершується, і виробник чекає. Потік при цьому вільний.", View("waiting", i));
            Take();

            if (!write.IsCompletedSuccessfully)
            {
                throw new InvalidOperationException("wait: запис не завершився після читання");
            }

            items.Add(i);
            r.Add("await Process(item)", $"Споживач забрав {consuming} і звільнив місце: {i} потрапляє в канал, виробник іде далі. Це і є backpressure.", View("writing", i));
        }

        channel.Writer.Complete();
        consuming = null;
        r.Add("channel.Writer.Complete()", "Виробник закінчив. Записане в каналі лишається й буде прочитане.", View("done", null));

        while (items.Count > 0)
        {
            Take();
            r.Add("await Process(item)", $"Споживач обробляє {consuming}.", View("done", null));
        }

        consuming = null;

        if (!channel.Reader.Completion.IsCompletedSuccessfully)
        {
            throw new InvalidOperationException("wait: канал мав завершитися");
        }

        r.Add("await foreach", "Канал порожній і закритий: await foreach завершується.", View("done", null));
        return r.Done();
    }

    private static string DropCode(string mode) => $$"""
        var channel = Channel.CreateBounded<int>(
            new BoundedChannelOptions(3) { FullMode = BoundedChannelFullMode.{{mode}} },
            itemDropped: item => Console.WriteLine($"відкинуто {item}"));

        for (int i = 1; i <= 5; i++)
        {
            channel.Writer.TryWrite(i);        // true навіть коли щось відкинуто
        }

        channel.Writer.Complete();

        while (channel.Reader.TryRead(out int item))
        {
            Console.WriteLine($"прочитано {item}");
        }
        """;

    public static Scene DropOldest() => Drop(BoundedChannelFullMode.DropOldest, "Прибрано найстаріший елемент", [1, 2], [3, 4, 5]);

    public static Scene DropNewest() => Drop(BoundedChannelFullMode.DropNewest, "Прибрано наймолодший із тих, що вже були в каналі", [3, 4], [1, 2, 5]);

    public static Scene DropWrite() => Drop(BoundedChannelFullMode.DropWrite, "Відкинуто сам новий елемент", [4, 5], [1, 2, 3]);

    private static Scene Drop(BoundedChannelFullMode mode, string what, int[] expectedDropped, int[] expectedRead)
    {
        var r = new Recorder(mode.ToString(), mode.ToString(), "channel", "Один потік пише, потім читає: порядок тут завжди такий.", DropCode(mode.ToString()));
        var items = new List<int>();
        var dropped = new List<int>();
        int? lost = null;

        Channel<int> channel = Channel.CreateBounded<int>(
            new BoundedChannelOptions(3) { FullMode = mode },
            itemDropped: item => lost = item);

        ChannelView View(string producer, int? value, int? consuming = null)
        {
            if (channel.Reader.Count != items.Count)
            {
                throw new InvalidOperationException($"{mode}: у каналі {channel.Reader.Count}, очікувано {items.Count}");
            }

            return new ChannelView(3, [.. items], producer, value, consuming, [.. dropped]);
        }

        r.Add("new BoundedChannelOptions(3)", $"Канал на три елементи з режимом {mode}. Споживач поки нічого не читає.", View("writing", null));

        for (int i = 1; i <= 5; i++)
        {
            lost = null;

            if (!channel.Writer.TryWrite(i))
            {
                throw new InvalidOperationException($"{mode}: TryWrite повернув false");
            }

            if (lost is not { } gone)
            {
                items.Add(i);
                r.Add("TryWrite(i)", $"Місце є: {i} записано.", View("writing", i));
                continue;
            }

            if (gone != i)
            {
                items.Remove(gone);
                items.Add(i);
            }

            dropped.Add(gone);
            r.Out.Add($"відкинуто {gone}");
            r.Add("TryWrite(i)", $"Канал повний, пишемо {i}. {what}: {gone}. TryWrite однаково повернув true.", View("writing", i));
        }

        channel.Writer.Complete();
        r.Add("channel.Writer.Complete()", "Записувати більше нічого. Тепер читаємо.", View("done", null));
        var read = new List<int>();

        while (channel.Reader.TryRead(out int item))
        {
            if (item != items[0])
            {
                throw new InvalidOperationException($"{mode}: прочитано {item}, очікувано {items[0]}");
            }

            items.RemoveAt(0);
            read.Add(item);
            r.Out.Add($"прочитано {item}");
            r.Add("прочитано {item}", $"Читаємо {item}.", View("done", null, item));
        }

        if (!dropped.SequenceEqual(expectedDropped) || !read.SequenceEqual(expectedRead))
        {
            throw new InvalidOperationException($"{mode}: відкинуто {string.Join(",", dropped)}, прочитано {string.Join(",", read)}");
        }

        return r.Done();
    }
}
