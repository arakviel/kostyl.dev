// Коваріантність результату й контраваріантність параметра
Factory factory = Shelter.CreateDog;
Animal pet = factory();
Console.WriteLine(pet.GetType().Name);

Treatment treatment = Shelter.Heal;
treatment(new Dog());

Func<Dog> dogs = Shelter.CreateDog;
Func<Animal> animals = dogs;

Action<Animal> heal = Shelter.Heal;
Action<Dog> healDog = heal;

Console.WriteLine(animals().GetType().Name);
healDog(new Dog());

delegate Animal Factory();

delegate void Treatment(Dog dog);

class Animal
{
}

class Dog : Animal
{
}

static class Shelter
{
    public static Dog CreateDog() => new Dog();

    public static void Heal(Animal animal) => Console.WriteLine($"лікуємо: {animal.GetType().Name}");
}
