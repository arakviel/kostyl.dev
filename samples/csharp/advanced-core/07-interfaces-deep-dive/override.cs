// Похідний інтерфейс може замінити реалізацію базового
IAnimal[] animals = [new Animal(), new Dog(), new Puppy()];

foreach (IAnimal animal in animals)
{
    animal.Speak();
}

interface IAnimal
{
    void Speak() => Console.WriteLine("...");
}

interface IDog : IAnimal
{
    void IAnimal.Speak() => Console.WriteLine("гав");
}

interface IPuppy : IDog
{
    void IAnimal.Speak() => Console.WriteLine("тяв");
}

class Animal : IAnimal;

class Dog : IDog;

class Puppy : IPuppy;
