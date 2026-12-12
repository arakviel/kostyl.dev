// override перевіряється компілятором: метод має бути віртуальним, із тим самим підписом і доступом
class Person
{
    public void Walk() { }

    public virtual void Introduce() { }

    public virtual string Role() => "людина";
}

class Student : Person
{
    public override void Walk() { }

    public override void Introduce(int course) { }

    protected override string Role() => "студент";
}

class Teacher : Person
{
    private virtual void Teach() { }
}
