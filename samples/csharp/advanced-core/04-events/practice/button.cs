// Кнопка з двома підписниками
Button button = new Button("Зберегти");
ClickCounter counter = new ClickCounter();

button.Clicked += counter.Count;
button.Clicked += Logger.Write;

button.Click();
button.Click();

button.Clicked -= Logger.Write;
button.Click();

Console.WriteLine($"натискань: {counter.Total}");

class Button
{
    public Button(string text) => Text = text;

    public string Text { get; }

    public event EventHandler? Clicked;

    public void Click() => Clicked?.Invoke(this, EventArgs.Empty);
}

class ClickCounter
{
    public int Total { get; private set; }

    public void Count(object? sender, EventArgs e) => Total++;
}

static class Logger
{
    public static void Write(object? sender, EventArgs e)
    {
        if (sender is Button button)
        {
            Console.WriteLine($"натиснуто «{button.Text}»");
        }
    }
}
