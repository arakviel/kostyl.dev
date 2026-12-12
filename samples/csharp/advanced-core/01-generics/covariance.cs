// out T: інтерфейс лише віддає T, тому Shelf<Dog> підходить як IReadOnlyShelf<Animal>
Shelf<Dog> dogs = new Shelf<Dog>();
dogs.Add(new Dog("Рекс"));
dogs.Add(new Dog("Бім"));

IReadOnlyShelf<Animal> animals = dogs;
PrintAll(animals);

List<Dog> list = [new Dog("Лорд")];
IEnumerable<Animal> sequence = list; // IEnumerable<out T> з бібліотеки

foreach (Animal animal in sequence)
{
    Console.WriteLine(animal.Name);
}

static void PrintAll(IReadOnlyShelf<Animal> shelf)
{
    for (int i = 0; i < shelf.Count; i++)
    {
        Console.WriteLine(shelf.Get(i).Name);
    }
}

interface IReadOnlyShelf<out T>
{
    int Count { get; }

    T Get(int index);
}

class Shelf<T> : IReadOnlyShelf<T>
{
    private readonly List<T> _items = [];

    public int Count => _items.Count;

    public void Add(T item) => _items.Add(item);

    public T Get(int index) => _items[index];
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
