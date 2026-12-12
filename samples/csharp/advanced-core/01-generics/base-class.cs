// Обмеження базовим класом: доступні його члени, а тип лишається точним
Shelter<Dog> dogs = new Shelter<Dog>();
dogs.Add(new Dog("Рекс"));
dogs.Add(new Dog("Бім"));
dogs.RollCall();

Dog first = dogs.First(); // повертається Dog, а не Animal
first.Fetch();

class Shelter<T> where T : Animal
{
    private readonly List<T> _residents = [];

    public void Add(T animal) => _residents.Add(animal);

    public T First() => _residents[0];

    public void RollCall()
    {
        foreach (T animal in _residents)
        {
            Console.WriteLine($"{animal.Name}: {animal.Voice()}");
        }
    }
}

abstract class Animal
{
    public string Name { get; }

    protected Animal(string name) => Name = name;

    public abstract string Voice();
}

class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }

    public override string Voice() => "гав";

    public void Fetch() => Console.WriteLine($"{Name} приносить м'яч");
}
