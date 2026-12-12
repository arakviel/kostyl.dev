// Перевизначення може повертати точніший тип, ніж метод базового класу
DogShelter shelter = new DogShelter();
Dog dog = shelter.Take();

Shelter general = shelter;
Animal animal = general.Take();

Console.WriteLine($"через DogShelter: {dog.GetType().Name}");
Console.WriteLine($"через Shelter:    {animal.GetType().Name}");

class Animal { }

class Dog : Animal { }

class Shelter
{
    public virtual Animal Take() => new Animal();
}

class DogShelter : Shelter
{
    public override Dog Take() => new Dog();
}
