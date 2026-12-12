ISound first = new Puppy();
Dog second = new Puppy();
Puppy third = new Puppy();
ISound fourth = new Robot();
Dog fifth = new Robot();

first.Make();
second.Make();
third.Make();
fourth.Make();
fifth.Make();

interface ISound
{
    void Make();
}

class Dog : ISound
{
    public void Make() => Console.WriteLine("гав");
}

class Puppy : Dog
{
    public new void Make() => Console.WriteLine("тяв");
}

class Robot : Dog, ISound
{
    public new void Make() => Console.WriteLine("біп");
}
