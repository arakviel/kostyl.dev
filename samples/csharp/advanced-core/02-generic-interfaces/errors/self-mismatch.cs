// Оголошення Cat компілюється, а використати його з методом не вийде
Cat first = new Cat();
Cat second = new Cat();
Console.WriteLine(Larger(first, second));

static T Larger<T>(T left, T right) where T : IBiggerThan<T> => left.IsBiggerThan(right) ? left : right;

interface IBiggerThan<TSelf> where TSelf : IBiggerThan<TSelf>
{
    bool IsBiggerThan(TSelf other);
}

class Dog : IBiggerThan<Dog>
{
    public bool IsBiggerThan(Dog other) => true;
}

class Cat : IBiggerThan<Dog>
{
    public bool IsBiggerThan(Dog other) => false;
}
