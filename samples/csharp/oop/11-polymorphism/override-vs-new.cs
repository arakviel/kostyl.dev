// override замінює метод для всіх змінних, new створює другий, окремий метод
Person overridden = new Student();
Person hidden = new Teacher();

Console.WriteLine($"override через Person: {overridden.Role()}");
Console.WriteLine($"new через Person:      {hidden.Role()}");
Console.WriteLine($"new через Teacher:     {((Teacher)hidden).Role()}");

class Person
{
    public virtual string Role() => "людина";
}

class Student : Person
{
    public override string Role() => "студент";
}

class Teacher : Person
{
    public new string Role() => "викладач";
}
