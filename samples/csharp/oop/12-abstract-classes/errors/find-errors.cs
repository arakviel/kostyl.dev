abstract class Device
{
    public abstract void TurnOn();

    public abstract void TurnOff() { }
}

class Lamp : Device
{
    public void TurnOn() { }

    public override void TurnOff() { }

    public abstract void Dim();
}
