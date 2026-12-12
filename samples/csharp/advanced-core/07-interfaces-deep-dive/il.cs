// Реалізація за замовчуванням і явна реалізація в IL
IGreeter greeter = new Person();
greeter.Greet();
greeter.Wave();

interface IGreeter
{
    void Greet() => Console.WriteLine("вітаю");

    void Wave();
}

class Person : IGreeter
{
    void IGreeter.Wave() => Console.WriteLine("махає");
}
