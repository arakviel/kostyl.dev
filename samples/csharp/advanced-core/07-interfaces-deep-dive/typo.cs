// Помилка в назві не помічається: спрацьовує реалізація за замовчуванням
IGreeter greeter = new Robot();
greeter.Greet();

interface IGreeter
{
    void Greet() => Console.WriteLine("вітання за замовчуванням");
}

class Robot : IGreeter
{
    public void Great() => Console.WriteLine("біп-біп");
}
