// Викликати реалізацію базового інтерфейсу через base не можна
IDevice device = new Printer();
device.Start();

interface IDevice
{
    void Start() => Console.WriteLine("пристрій увімкнено");
}

interface ILaser : IDevice
{
    void IDevice.Start()
    {
        base.Start();
        Console.WriteLine("прогрів");
    }
}

class Printer : ILaser;
