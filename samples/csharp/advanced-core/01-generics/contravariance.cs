// in T: інтерфейс лише приймає T, тому порівняння тварин годиться для собак
List<Dog> dogs = [new Dog("Рекс"), new Dog("Бім"), new Dog("Лорд")];
dogs.Sort(new ByName()); // IComparer<Animal> там, де треба IComparer<Dog>

foreach (Dog dog in dogs)
{
    Console.WriteLine(dog.Name);
}

IClinic<Animal> clinic = new Clinic();
IClinic<Dog> forDogs = clinic;
forDogs.Treat(dogs[0]);

interface IClinic<in T>
{
    void Treat(T patient);
}

class Clinic : IClinic<Animal>
{
    public void Treat(Animal patient) => Console.WriteLine($"лікуємо: {patient.Name}");
}

class ByName : IComparer<Animal>
{
    public int Compare(Animal? left, Animal? right) => string.CompareOrdinal(left?.Name, right?.Name);
}

class Animal
{
    public string Name { get; }

    public Animal(string name) => Name = name;
}

class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }
}
