// Рівень 2. Тариф за типом і властивостями транспорту
Vehicle[] vehicles =
[
    new Car(2, false),
    new Car(5, true),
    new Truck(3, false),
    new Truck(20, true),
    new Motorcycle()
];

foreach (Vehicle vehicle in vehicles)
{
    int toll = vehicle switch
    {
        Car { Electric: true } => 0,
        Car { Seats: > 4 } => 70,
        Car => 50,
        Truck(var tons, true) => 100 + tons * 10,
        Truck(var tons, false) => tons * 10,
        Motorcycle => 25,
        _ => throw new ArgumentException("невідомий транспорт")
    };

    Console.WriteLine($"{vehicle}: {toll} грн");
}

abstract record Vehicle;

record Car(int Seats, bool Electric) : Vehicle;

record Truck(int Tons, bool Trailer) : Vehicle;

record Motorcycle : Vehicle;
