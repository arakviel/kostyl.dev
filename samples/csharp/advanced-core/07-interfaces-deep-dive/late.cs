// Метод похідного класу не заміняє реалізацію, поки інтерфейс не названо знову
ISound late = new Late();
ISound again = new Again();

late.Make();
again.Make();

interface ISound
{
    void Make() => Console.WriteLine("тиша");
}

class Silent : ISound;

class Late : Silent
{
    public void Make() => Console.WriteLine("Late: гудок");
}

class Again : Silent, ISound
{
    public void Make() => Console.WriteLine("Again: гудок");
}
