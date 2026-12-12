// Практичне завдання 4: прогрес завантаження
Download download = new Download(200);
download.Add(50);
Console.WriteLine($"{download.Loaded}/{download.Size} МБ, {download.Percent}%");

download.Add(500);
Console.WriteLine($"{download.Loaded}/{download.Size} МБ, {download.Percent}%, готово: {download.IsDone}");

class Download
{
    public int Size { get; }

    public int Loaded
    {
        get;
        private set => field = Math.Clamp(value, 0, Size);
    }

    public int Percent => Loaded * 100 / Size;
    public bool IsDone => Loaded == Size;

    public Download(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        Size = size;
    }

    public void Add(int megabytes)
    {
        Loaded += megabytes;
    }
}
