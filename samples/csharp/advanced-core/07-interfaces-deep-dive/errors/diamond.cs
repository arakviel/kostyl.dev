// Жодна з двох реалізацій не є конкретнішою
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

class Printer : ILaser, INetworked;
