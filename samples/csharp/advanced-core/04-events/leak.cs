// Чи прибере збирач сміття підписника (WeakReference не утримує об'єкт)
using System.Runtime.CompilerServices;

Station station = new Station();

WeakReference forgotten = Create(station, unsubscribe: false);
WeakReference released = Create(station, unsubscribe: true);

GC.Collect();
GC.WaitForPendingFinalizers();
GC.Collect();

Console.WriteLine($"без -=: живий = {forgotten.IsAlive}");
Console.WriteLine($"з -=:   живий = {released.IsAlive}");

// окремий метод, щоб у Main не лишилося посилання на Screen
[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Create(Station station, bool unsubscribe)
{
    Screen screen = new Screen();
    station.Changed += screen.Show;

    if (unsubscribe)
    {
        station.Changed -= screen.Show;
    }

    return new WeakReference(screen);
}

class Station
{
    public event EventHandler? Changed;

    public void Raise() => Changed?.Invoke(this, EventArgs.Empty);
}

class Screen
{
    public void Show(object? sender, EventArgs e) => Console.WriteLine("оновлено");
}
