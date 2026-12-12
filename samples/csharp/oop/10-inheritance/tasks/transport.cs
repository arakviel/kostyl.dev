// Розв'язок «Спробуйте: транспорт»
Car car = new Car();
car.Brand = "Skoda";
car.Doors = 5;

Bicycle bicycle = new Bicycle();
bicycle.Brand = "Giant";
bicycle.Gears = 21;

car.Move();
bicycle.Move();
Console.WriteLine($"{car.Brand}: дверей {car.Doors}");
Console.WriteLine($"{bicycle.Brand}: передач {bicycle.Gears}");

class Vehicle
{
    public string Brand { get; set; } = "";

    public void Move() => Console.WriteLine($"{Brand} рухається");
}

class Car : Vehicle
{
    public int Doors { get; set; }
}

class Bicycle : Vehicle
{
    public int Gears { get; set; }
}
