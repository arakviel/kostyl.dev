// Похідний клас втручається в подію через метод On...
Sensor door = new Sensor();
Sensor smoke = new SmokeSensor();

door.Triggered += Panel.Report;
smoke.Triggered += Panel.Report;

door.Check();
smoke.Check();

class Sensor
{
    public event EventHandler? Triggered;

    public void Check() => OnTriggered(EventArgs.Empty);

    protected virtual void OnTriggered(EventArgs e) => Triggered?.Invoke(this, e);
}

class SmokeSensor : Sensor
{
    protected override void OnTriggered(EventArgs e)
    {
        Console.WriteLine("вмикаю сирену");
        base.OnTriggered(e);
    }
}

static class Panel
{
    public static void Report(object? sender, EventArgs e) => Console.WriteLine($"спрацював {sender?.GetType().Name}");
}
