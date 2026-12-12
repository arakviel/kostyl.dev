// Розв'язок «Спробуйте: лічильник натискань»
Button button = new Button();
button.Click();
button.Click();
button.Click();
Console.WriteLine($"натискань: {button.Clicks}");

button.Reset();
Console.WriteLine($"після Reset: {button.Clicks}");

class Button
{
    public int Clicks { get; private set; }

    public void Click()
    {
        Clicks++;
    }

    public void Reset()
    {
        Clicks = 0;
    }
}
