// Із власними add і remove подію не можна викликати навіть усередині класу
Clock clock = new Clock();

class Clock
{
    private EventHandler? _tick;

    public event EventHandler? Tick
    {
        add => _tick += value;
        remove => _tick -= value;
    }

    public void Advance() => Tick?.Invoke(this, EventArgs.Empty);
}
