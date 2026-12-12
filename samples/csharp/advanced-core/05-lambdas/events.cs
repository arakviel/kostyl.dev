// Відписати лямбду можна лише тим самим делегатом
Button button = new Button();
int clicks = 0;

button.Clicked += (_, _) => clicks++;
button.Clicked -= (_, _) => clicks++; // це вже інша лямбда
button.Click();
Console.WriteLine($"натискань: {clicks}");

EventHandler log = (_, _) => Console.WriteLine("  журнал: клік");
button.Clicked += log;
button.Click();

button.Clicked -= log;
button.Click();
Console.WriteLine($"натискань: {clicks}");

class Button
{
    public event EventHandler? Clicked;

    public void Click() => Clicked?.Invoke(this, EventArgs.Empty);
}
