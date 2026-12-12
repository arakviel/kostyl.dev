// Один параметр типу обмежує інший
List<Animal> zoo = [];
Dog[] dogs = [new Dog(), new Dog()];
Cat[] cats = [new Cat()];

AddAll(zoo, dogs);
AddAll(zoo, cats);
Console.WriteLine(zoo.Count);

static void AddAll<TTarget, TItem>(List<TTarget> target, TItem[] items)
    where TItem : TTarget
{
    foreach (TItem item in items)
    {
        target.Add(item);
    }
}

class Animal
{
}

class Dog : Animal
{
}

class Cat : Animal
{
}
