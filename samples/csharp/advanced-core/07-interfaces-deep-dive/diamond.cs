// Дві реалізації того самого члена: рішення приймає клас
IDevice device = new Printer();
device.Start();

interface IDevice
{
    void Start() => Console.WriteLine("пристрій увімкнено");
}

interface ILaser : IDevice
{
    void IDevice.Start() => Console.WriteLine("прогрів");
}

interface INetworked : IDevice
{
    void IDevice.Start() => Console.WriteLine("пошук мережі");
}

class Printer : ILaser, INetworked
{
    public void Start() => Console.WriteLine("принтер: прогрів і пошук мережі");
}
