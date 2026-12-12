// abstract скасовує реалізацію за замовчуванням
ICat cat = new Cat();
cat.Speak();

interface IAnimal
{
    void Speak() => Console.WriteLine("...");
}

interface ICat : IAnimal
{
    abstract void IAnimal.Speak();
}

class Cat : ICat;
