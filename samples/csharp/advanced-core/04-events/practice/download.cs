// Завантаження: поступ, скасування та завершення
using System.ComponentModel;

Downloader downloader = new Downloader();
downloader.ProgressChanged += Screen.Percent;
downloader.Completed += Screen.Result;

downloader.Start("звіт.pdf");

downloader.ProgressChanged += Guard.StopAtHalf;
downloader.Start("відео.mp4");

class ProgressEventArgs : CancelEventArgs
{
    public ProgressEventArgs(int percent) => Percent = percent;

    public int Percent { get; }
}

class CompletedEventArgs : EventArgs
{
    public CompletedEventArgs(string file, bool cancelled)
    {
        File = file;
        Cancelled = cancelled;
    }

    public string File { get; }

    public bool Cancelled { get; }
}

class Downloader
{
    public event EventHandler<ProgressEventArgs>? ProgressChanged;

    public event EventHandler<CompletedEventArgs>? Completed;

    public void Start(string file)
    {
        bool cancelled = false;

        for (int percent = 25; percent <= 100 && !cancelled; percent += 25)
        {
            ProgressEventArgs e = new ProgressEventArgs(percent);
            ProgressChanged?.Invoke(this, e);
            cancelled = e.Cancel;
        }

        Completed?.Invoke(this, new CompletedEventArgs(file, cancelled));
    }
}

static class Screen
{
    public static void Percent(object? sender, ProgressEventArgs e) => Console.WriteLine($"  {e.Percent}%");

    public static void Result(object? sender, CompletedEventArgs e) =>
        Console.WriteLine($"{e.File}: {(e.Cancelled ? "скасовано" : "готово")}");
}

static class Guard
{
    public static void StopAtHalf(object? sender, ProgressEventArgs e)
    {
        if (e.Percent >= 50)
        {
            e.Cancel = true;
        }
    }
}
