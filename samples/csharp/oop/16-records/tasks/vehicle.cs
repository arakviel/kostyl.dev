Vehicle car = new Car("AA1234BB", 5);
Vehicle truck = new Truck("BC5678CC", 12.5);

Vehicle moved = car with { Plate = "KA0001AA" };

Console.WriteLine(car);
Console.WriteLine(truck);
Console.WriteLine(moved);
Console.WriteLine(car == new Car("AA1234BB", 5));

abstract record Vehicle(string Plate);

record Car(string Plate, int Seats) : Vehicle(Plate);

record Truck(string Plate, double Tonnes) : Vehicle(Plate);
