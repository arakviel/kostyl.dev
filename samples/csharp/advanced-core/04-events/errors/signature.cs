// Обробник має відповідати типу делегата події
Door door = new Door();
door.Opened += Log.Write;

class Door
{
    public event EventHandler? Opened;

    public void Open() => Opened?.Invoke(this, EventArgs.Empty);
}

static class Log
{
    public static void Write(string text) => Console.WriteLine(text);
}
