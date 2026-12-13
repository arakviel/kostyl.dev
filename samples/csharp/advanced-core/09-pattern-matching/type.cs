// Шаблон типу: перевірка типу й нова змінна
Vehicle[] vehicles = [new Car(5), new Truck(12), new Bus(48), new Car(2)];

foreach (Vehicle vehicle in vehicles)
{
    string info = vehicle switch
    {
        Bus bus => $"автобус, місць: {bus.Seats}",
        Car car when car.Seats == 2 => "двомісне авто",
        Car car => $"авто, місць: {car.Seats}",
        Truck => "вантажівка",
        _ => "невідомий транспорт"
    };

    Console.WriteLine(info);
}

object value = 42;

if (value is int number)
{
    Console.WriteLine(number + 1);
}

Console.WriteLine($"long: {value is long}");
Console.WriteLine($"IComparable: {value is IComparable}");

abstract record Vehicle;

record Car(int Seats) : Vehicle;

record Truck(int Tons) : Vehicle;

record Bus(int Seats) : Vehicle;
