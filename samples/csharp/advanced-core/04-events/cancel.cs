// Підписник може скасувати дію через аргументи події
using System.ComponentModel;

Editor editor = new Editor();
editor.Closing += Guard.RequireSaving;

editor.Type("чернетка");
editor.Close();

editor.Save();
editor.Close();

class Editor
{
    public bool HasChanges { get; private set; }

    public event EventHandler<CancelEventArgs>? Closing;

    public void Type(string text) => HasChanges = true;

    public void Save() => HasChanges = false;

    public void Close()
    {
        CancelEventArgs e = new CancelEventArgs();
        Closing?.Invoke(this, e);

        Console.WriteLine(e.Cancel ? "закриття скасовано" : "редактор закрито");
    }
}

static class Guard
{
    public static void RequireSaving(object? sender, CancelEventArgs e)
    {
        if (sender is Editor editor && editor.HasChanges)
        {
            Console.WriteLine("є незбережені зміни");
            e.Cancel = true;
        }
    }
}
