// Метод базового класу сильніший за реалізацію за замовчуванням
ISound sound = new Horn();
sound.Make();

interface ISound
{
    void Make() => Console.WriteLine("тиша");
}

class Vehicle
{
    public void Make() => Console.WriteLine("біп");
}

class Horn : Vehicle, ISound;
