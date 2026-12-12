// Розв'язок «Спробуйте: зоопарк»
Animal[] animals = [new Dog("Бим"), new Cat("Мурка"), new Dog("Рекс")];

int dogs = 0;
foreach (Animal animal in animals)
{
    if (animal is Dog dog)
    {
        dogs++;
        dog.Bark();
    }

    Cat? cat = animal as Cat;
    cat?.Purr();
}

Console.WriteLine($"собак: {dogs} із {animals.Length}");

class Animal
{
    public string Name { get; }

    public Animal(string name) => Name = name;
}

class Dog : Animal
{
    public Dog(string name) : base(name) { }

    public void Bark() => Console.WriteLine($"{Name}: гав");
}

class Cat : Animal
{
    public Cat(string name) : base(name) { }

    public void Purr() => Console.WriteLine($"{Name}: мур");
}
