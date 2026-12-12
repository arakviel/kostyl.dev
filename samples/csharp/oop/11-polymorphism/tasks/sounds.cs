Animal[] animals = [new Dog(), new Cat(), new Fish()];

foreach (Animal animal in animals)
{
    Console.WriteLine($"{animal.GetType().Name}: {animal.Sound()}");
}

class Animal
{
    public virtual string Sound() => "...";
}

class Dog : Animal
{
    public override string Sound() => "гав";
}

class Cat : Animal
{
    public override string Sound() => "няв";
}

class Fish : Animal
{
}
