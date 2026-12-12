// Навіть похідний клас не викликає подію базового напряму
new SmokeSensor().Test();

class Sensor
{
    public event EventHandler? Triggered;

    public void Check() => Triggered?.Invoke(this, EventArgs.Empty);
}

class SmokeSensor : Sensor
{
    public void Test() => Triggered?.Invoke(this, EventArgs.Empty);
}
