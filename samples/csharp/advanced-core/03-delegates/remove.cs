// -= шукає той самий метод на тому самому об'єкті
Device lamp = new Device("лампа");
Device fan = new Device("вентилятор");

Step? steps = lamp.Start;
steps += fan.Start;

steps -= new Device("лампа").Start;
Console.WriteLine(steps?.GetInvocationList().Length);

steps -= lamp.Start;
Console.WriteLine(steps?.GetInvocationList().Length);
steps?.Invoke();

delegate void Step();

class Device
{
    private readonly string _name;

    public Device(string name) => _name = name;

    public void Start() => Console.WriteLine($"увімкнено: {_name}");
}
