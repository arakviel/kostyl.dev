// Власні add і remove: клас сам вирішує, що робити з підпискою
Clock clock = new Clock();

clock.Tick += Screen.Show;
clock.Tick += Screen.Beep;
clock.Advance();

clock.Tick -= Screen.Beep;
clock.Tick -= Screen.Show;
clock.Advance();

class Clock
{
    private EventHandler? _tick;

    public event EventHandler? Tick
    {
        add
        {
            if (_tick is null)
            {
                Console.WriteLine("перший підписник: запускаю таймер");
            }

            _tick += value;
        }
        remove
        {
            _tick -= value;

            if (_tick is null)
            {
                Console.WriteLine("підписників немає: зупиняю таймер");
            }
        }
    }

    public void Advance() => _tick?.Invoke(this, EventArgs.Empty);
}

static class Screen
{
    public static void Show(object? sender, EventArgs e) => Console.WriteLine("тік на екрані");

    public static void Beep(object? sender, EventArgs e) => Console.WriteLine("тік у динаміку");
}
