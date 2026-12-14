// IAsyncDisposable: асинхронне звільнення та await using
await using (AsyncLog log = new())
{
    await log.WriteAsync("перший рядок");
}

Console.WriteLine("після блоку");

class AsyncLog : IAsyncDisposable
{
    public async Task WriteAsync(string line)
    {
        await Task.Delay(10);
        Console.WriteLine($"записано: {line}");
    }

    public async ValueTask DisposeAsync()
    {
        await Task.Delay(10);
        Console.WriteLine("буфер скинуто, файл закрито");
    }
}
