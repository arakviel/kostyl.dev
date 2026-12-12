// Спільну частину виносять у статичний метод інтерфейсу
IDevice device = new Printer();
device.Start();

interface IDevice
{
    void Start() => StartCore();

    protected static void StartCore() => Console.WriteLine("пристрій увімкнено");
}

interface ILaser : IDevice
{
    void IDevice.Start()
    {
        StartCore();
        Console.WriteLine("прогрів");
    }
}

class Printer : ILaser;
