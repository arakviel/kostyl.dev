// Видавець викликає обробники по одному, щоб збій не зупинив решту
Button button = new Button();

button.Clicked += Handlers.Count;
button.Clicked += Handlers.Broken;
button.Clicked += Handlers.Sound;

button.Click();

class Button
{
    public event EventHandler? Clicked;

    public void Click()
    {
        foreach (EventHandler handler in Delegate.EnumerateInvocationList(Clicked))
        {
            try
            {
                handler(this, EventArgs.Empty);
            }
            catch (InvalidOperationException error)
            {
                Console.WriteLine($"обробник зламався: {error.Message}");
            }
        }
    }
}

static class Handlers
{
    public static void Count(object? sender, EventArgs e) => Console.WriteLine("клік враховано");

    public static void Broken(object? sender, EventArgs e) => throw new InvalidOperationException("немає мережі");

    public static void Sound(object? sender, EventArgs e) => Console.WriteLine("звук кліку");
}
